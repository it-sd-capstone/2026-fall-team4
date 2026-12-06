document.addEventListener('DOMContentLoaded', () => {
    const firstFieldError = document.querySelector('form [data-valmsg-for].field-validation-error');
    const fieldName = firstFieldError?.getAttribute('data-valmsg-for');
    const form = firstFieldError?.closest('form');
    const invalidField = fieldName && form
        ? Array.from(form.elements).find(field => field.name === fieldName && field.type !== 'hidden' && !field.disabled)
        : null;

    invalidField?.focus();

    document.querySelectorAll('[data-dismiss-alert]').forEach(button => {
        button.addEventListener('click', () => button.closest('.alert-popout')?.remove());
    });

    const toggleBtn = document.getElementById('theme-toggle');
    const themeIcon = document.getElementById('theme-icon');
    const htmlElement = document.documentElement;

    if (!toggleBtn || !themeIcon) return;

    const updateIcon = (theme) => {
        themeIcon.textContent = theme === 'light' ? '🌙' : '☀️';
    };

    const currentTheme = htmlElement.getAttribute('data-theme') || 'dark';
    updateIcon(currentTheme);

    toggleBtn.addEventListener('click', () => {
        const activeTheme = htmlElement.getAttribute('data-theme');
        const nextTheme = activeTheme === 'light' ? 'dark' : 'light';

        htmlElement.setAttribute('data-theme', nextTheme);
        localStorage.setItem('etf-theme', nextTheme);
        updateIcon(nextTheme);
    });
});