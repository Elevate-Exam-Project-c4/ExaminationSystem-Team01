namespace exam_system.Features.Identity.ResetPassword.ViewModels
{
    public class ResetPasswordViewModel
    {
        public string? ResetToken { get; init; }

        public string? NewPassword { get; init; }

        public string? ConfirmPassword { get; init; }
    }
}
