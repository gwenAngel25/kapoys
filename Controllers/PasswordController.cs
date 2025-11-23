using AttendanceSystem.Data;
using AttendanceSystem.Models;
using AttendanceSystem.ViewModels;
using AttendanceSystem.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace AttendanceSystem.Controllers
{
    public class PasswordController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IEmailService _emailService;

        public PasswordController(AppDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        // GET: Password/ForgotPassword
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        // POST: Password/ForgotPassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                // Find user by email
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == model.Email);

                // Always show success message (security best practice - don't reveal if email exists)
                if (user == null)
                {
                    TempData["Success"] = "If an account with that email exists, a password reset link has been sent.";
                    return RedirectToAction(nameof(ForgotPasswordConfirmation));
                }

                // Check if user is active
                if (!user.IsActive)
                {
                    TempData["Success"] = "If an account with that email exists, a password reset link has been sent.";
                    return RedirectToAction(nameof(ForgotPasswordConfirmation));
                }

                // Generate reset token
                var resetToken = GenerateSecureToken();

                // Create password reset record
                var passwordReset = new PasswordReset
                {
                    UserId = user.Id,
                    ResetToken = resetToken,
                    CreatedAt = DateTime.Now,
                    ExpiresAt = DateTime.Now.AddHours(1), // Token expires in 1 hour
                    IsUsed = false
                };

                _context.PasswordResets.Add(passwordReset);
                await _context.SaveChangesAsync();

                // Generate reset link
                var resetLink = Url.Action(
                    nameof(ResetPassword),
                    "Password",
                    new { token = resetToken, email = user.Email },
                    Request.Scheme
                );

                // Send email
                try
                {
                    await _emailService.SendPasswordResetEmailAsync(user.Email, user.Name, resetLink ?? "");
                    TempData["Success"] = "If an account with that email exists, a password reset link has been sent.";
                }
                catch (Exception emailEx)
                {
                    // Log error but don't expose to user
                    Console.WriteLine($"Email error: {emailEx.Message}");
                    TempData["Error"] = "There was an error sending the reset email. Please contact support.";
                    return View(model);
                }

                return RedirectToAction(nameof(ForgotPasswordConfirmation));
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"An error occurred: {ex.Message}";
                return View(model);
            }
        }

        // GET: Password/ForgotPasswordConfirmation
        [HttpGet]
        public IActionResult ForgotPasswordConfirmation()
        {
            return View();
        }

        // GET: Password/ResetPassword
        [HttpGet]
        public async Task<IActionResult> ResetPassword(string token, string email)
        {
            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(email))
            {
                TempData["Error"] = "Invalid password reset link.";
                return RedirectToAction("Index", "Login");
            }

            try
            {
                // Verify token exists and is valid
                var resetRecord = await _context.PasswordResets
                    .Include(pr => pr.User)
                    .FirstOrDefaultAsync(pr =>
                        pr.ResetToken == token &&
                        pr.User.Email == email &&
                        !pr.IsUsed &&
                        pr.ExpiresAt > DateTime.Now
                    );

                if (resetRecord == null)
                {
                    TempData["Error"] = "This password reset link is invalid or has expired.";
                    return RedirectToAction("Index", "Login");
                }

                var model = new ResetPasswordViewModel
                {
                    Token = token,
                    Email = email
                };

                return View(model);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"An error occurred: {ex.Message}";
                return RedirectToAction("Index", "Login");
            }
        }

        // POST: Password/ResetPassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                // Find the reset record
                var resetRecord = await _context.PasswordResets
                    .Include(pr => pr.User)
                    .FirstOrDefaultAsync(pr =>
                        pr.ResetToken == model.Token &&
                        pr.User.Email == model.Email &&
                        !pr.IsUsed &&
                        pr.ExpiresAt > DateTime.Now
                    );

                if (resetRecord == null)
                {
                    TempData["Error"] = "This password reset link is invalid or has expired.";
                    return RedirectToAction("Index", "Login");
                }

                // Update user password
                var user = resetRecord.User;
                if (user != null)
                {
                    user.Password = BCrypt.Net.BCrypt.HashPassword(model.NewPassword);
                    user.UpdatedAt = DateTime.Now;

                    // Mark reset token as used
                    resetRecord.IsUsed = true;
                    resetRecord.UsedAt = DateTime.Now;

                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Your password has been reset successfully! You can now log in with your new password.";
                    return RedirectToAction(nameof(ResetPasswordConfirmation));
                }

                TempData["Error"] = "User not found.";
                return RedirectToAction("Index", "Login");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"An error occurred while resetting your password: {ex.Message}";
                return View(model);
            }
        }

        // GET: Password/ResetPasswordConfirmation
        [HttpGet]
        public IActionResult ResetPasswordConfirmation()
        {
            return View();
        }

        // Helper method to generate secure token
        private string GenerateSecureToken()
        {
            using (var rng = RandomNumberGenerator.Create())
            {
                var tokenData = new byte[32];
                rng.GetBytes(tokenData);
                return Convert.ToBase64String(tokenData)
                    .Replace("+", "-")
                    .Replace("/", "_")
                    .Replace("=", "");
            }
        }

        // Admin: View all password reset requests
        [HttpGet]
        public async Task<IActionResult> ResetHistory()
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "Admin")
            {
                return RedirectToAction("Index", "Login");
            }

            try
            {
                var resets = await _context.PasswordResets
                    .Include(pr => pr.User)
                    .OrderByDescending(pr => pr.CreatedAt)
                    .Take(100)
                    .ToListAsync();

                return View(resets);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading reset history: {ex.Message}";
                return View(new List<PasswordReset>());
            }
        }

        // Clean up expired tokens (run periodically)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CleanupExpiredTokens()
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "Admin")
            {
                return RedirectToAction("Index", "Login");
            }

            try
            {
                var expiredTokens = await _context.PasswordResets
                    .Where(pr => pr.ExpiresAt < DateTime.Now || pr.IsUsed)
                    .ToListAsync();

                if (expiredTokens.Any())
                {
                    _context.PasswordResets.RemoveRange(expiredTokens);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = $"Cleaned up {expiredTokens.Count} expired/used tokens.";
                }
                else
                {
                    TempData["Info"] = "No expired tokens to clean up.";
                }

                return RedirectToAction(nameof(ResetHistory));
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error cleaning up tokens: {ex.Message}";
                return RedirectToAction(nameof(ResetHistory));
            }
        }
    }
}