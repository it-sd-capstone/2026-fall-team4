// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using EventTicketFlow.Data;

namespace EventTicketFlow.Areas.Identity.Pages.Account;

public class ConfirmEmailChangeModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly AppDbContext _context;
    private readonly ILogger<ConfirmEmailChangeModel> _logger;

    public ConfirmEmailChangeModel(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        AppDbContext context,
        ILogger<ConfirmEmailChangeModel> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _context = context;
        _logger = logger;
    }

    [TempData]
    public string? StatusMessage { get; set; }

    public async Task<IActionResult> OnGetAsync(string userId, string email, string code)
    {
        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(code))
        {
            return RedirectToPage("/Index");
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return NotFound($"Unable to load user with ID '{userId}'.");
        }

        var trimmedEmail = email.Trim();
        var previousEmail = await _userManager.GetEmailAsync(user);

        // Handle repeated clicks or email-client link prefetching gracefully
        if (string.Equals(previousEmail, trimmedEmail, StringComparison.OrdinalIgnoreCase) && user.EmailConfirmed)
        {
            StatusMessage = "Thank you for confirming your email change.";
            return Page();
        }

        // Guard against another account claiming this email while the link was pending
        var existingUser = await _userManager.FindByEmailAsync(trimmedEmail);
        if (existingUser != null && existingUser.Id != user.Id)
        {
            StatusMessage = "Error: That email address is already associated with another account.";
            return Page();
        }

        string decodedCode;
        try
        {
            decodedCode = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
        }
        catch (FormatException)
        {
            StatusMessage = "Error: The email confirmation link is invalid or corrupted.";
            return Page();
        }

        var result = await _userManager.ChangeEmailAsync(user, trimmedEmail, decodedCode);
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            _logger.LogWarning("Failed to change email for user {UserId}: {Errors}", userId, errors);
            StatusMessage = "Error changing email. The confirmation link may have expired—please request a new one.";
            return Page();
        }

        // Keep UserName synchronized with Email
        var setUserNameResult = await _userManager.SetUserNameAsync(user, trimmedEmail);
        if (!setUserNameResult.Succeeded)
        {
            var errors = string.Join("; ", setUserNameResult.Errors.Select(e => e.Description));
            _logger.LogWarning("Email changed for user {UserId}, but failed to update username: {Errors}", userId, errors);
            StatusMessage = "Error changing user name.";
            return Page();
        }

        // Keep matching Customer record email in sync if the user has prior ticket purchases
        if (!string.IsNullOrWhiteSpace(previousEmail))
        {
            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.Email.ToLower() == previousEmail.ToLower());
            if (customer != null)
            {
                customer.Email = trimmedEmail;
                await _context.SaveChangesAsync();
            }
        }

        await _signInManager.RefreshSignInAsync(user);
        StatusMessage = "Thank you for confirming your email change.";
        return Page();
    }
}