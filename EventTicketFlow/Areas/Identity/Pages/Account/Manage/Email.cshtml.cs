// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using EventTicketFlow.Data;
using EventTicketFlow.Services;

namespace EventTicketFlow.Areas.Identity.Pages.Account.Manage;

public class EmailModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IEmailSender _emailSender;
    private readonly ILogger<EmailModel> _logger;

    public EmailModel(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IEmailSender emailSender,
        ILogger<EmailModel> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _emailSender = emailSender;
        _logger = logger;
    }

    public string? Email { get; set; }

    public bool IsEmailConfirmed { get; set; }

    [TempData]
    public string? StatusMessage { get; set; }

    [BindProperty]
    public InputModel Input { get; set; } = default!;

    public class InputModel
    {
        [Required]
        [EmailAddress]
        [Display(Name = "New Email")]
        public string NewEmail { get; set; } = default!;
    }

    private async Task LoadAsync(ApplicationUser user)
    {
        var email = await _userManager.GetEmailAsync(user);
        Email = email;

        Input = new InputModel
        {
            NewEmail = string.Empty,
        };

        IsEmailConfirmed = await _userManager.IsEmailConfirmedAsync(user);
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
        }

        await LoadAsync(user);
        return Page();
    }

    public async Task<IActionResult> OnPostChangeEmailAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
        }

        if (!ModelState.IsValid)
        {
            await LoadAsync(user);
            return Page();
        }

        var currentEmail = await _userManager.GetEmailAsync(user);
        var newEmail = Input.NewEmail.Trim();

        if (string.Equals(newEmail, currentEmail, StringComparison.OrdinalIgnoreCase))
        {
            StatusMessage = "Your email is unchanged.";
            return RedirectToPage();
        }

        // Prevent sending a confirmation link if another account already uses this email
        var existingUser = await _userManager.FindByEmailAsync(newEmail);
        if (existingUser != null && existingUser.Id != user.Id)
        {
            ModelState.AddModelError("Input.NewEmail", "That email address is already in use by another account.");
            await LoadAsync(user);
            return Page();
        }

        var userId = await _userManager.GetUserIdAsync(user);
        var code = await _userManager.GenerateChangeEmailTokenAsync(user, newEmail);
        code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
        try
        {
            var callbackUrl = Url.EmailPage(
                "/Account/ConfirmEmailChange",
                new { area = "Identity", userId = userId, email = newEmail, code = code });
            await _emailSender.SendEmailAsync(
                newEmail,
                "Confirm your new email address",
                $"<p>Confirm your new Event Ticket Flow email address: <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>Confirm email change</a>.</p><p>If you did not request this, you can ignore this email.</p>");
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Unable to send the email change confirmation.");
            StatusMessage = "Error: The confirmation email could not be sent. Please try again later.";
            return RedirectToPage();
        }

        StatusMessage = "Confirmation link to change email sent. Please check your email.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostSendVerificationEmailAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
        }

        var userId = await _userManager.GetUserIdAsync(user);
        var email = await _userManager.GetEmailAsync(user);
        if (string.IsNullOrWhiteSpace(email))
        {
            StatusMessage = "Error: Your account does not have an email address to verify.";
            return RedirectToPage();
        }

        var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
        try
        {
            var callbackUrl = Url.EmailPage(
                "/Account/ConfirmEmail",
                new { area = "Identity", userId = userId, code = code });
            await _emailSender.SendEmailAsync(
                email,
                "Confirm your email",
                $"<p>Confirm your Event Ticket Flow email address: <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>Confirm your email</a>.</p>");
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Unable to send the email verification.");
            StatusMessage = "Error: The verification email could not be sent. Please try again later.";
            return RedirectToPage();
        }

        StatusMessage = "Verification email sent. Please check your email.";
        return RedirectToPage();
    }
}