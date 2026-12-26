// PORTED_CLASS: Assets.Core.Manager.Payments.Yokassa.YookassaEmail
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Assets.Core.Models.Users.TempModels;
using Utils;

namespace Assets.Core.Manager.Payments.Yokassa
{
    public class YookassaEmail : ITempModel
    {
        private readonly string _playerKey = "email";
        private readonly string _emailPattern = ".{2,}@.{1,}\\..{1,}";
        private readonly string _isRequiredKey = "isRequired";
        private string _tempEmail;

        // PORTED_RVA: 0x5808c58
        public static string Id => "YookassaEmail";

        // PORTED_RVA: 0x5808c98
        // PORTED_RVA: 0x5808ca0
        public bool IsEditing { get; private set; }

        // PORTED_RVA: 0x58091b4
        public YookassaEmail()
        {
        }

        // PORTED_RVA: 0x5808ca8
        // PORTED_RVA: 0x580925c
        // PORTED_RVA: 0x58092c4
        // PORTED_RVA: 0x58092cc
        public bool CheckEmailFormat(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                return false;
            }
            string trimmed = email.Trim();
            if (string.IsNullOrEmpty(trimmed))
            {
                return false;
            }
            if (!Regex.Match(trimmed, _emailPattern).Success)
            {
                return false;
            }
            if (trimmed.Count(c => c == '@') != 1)
            {
                return false;
            }
            return !trimmed.StartsWith(".") && !trimmed.EndsWith(".");
        }

        // PORTED_RVA: 0x5808e78
        public string GetEmail()
        {
            if (!LdoePlayerPrefs.HasKey(_playerKey))
            {
                return string.Empty;
            }
            byte[] bytes = LdoePlayerPrefs.GetBytes(_playerKey);
            return Encoding.UTF8.GetString(bytes);
        }

        // PORTED_RVA: 0x5808f40
        public void SaveEmail(string email)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(email.Trim());
            LdoePlayerPrefs.SetBytes(_playerKey, bytes);
            _tempEmail = string.Empty;
            IsEditing = false;
        }

        // PORTED_RVA: 0x5809010
        public bool IsRequired()
        {
            if (!LdoePlayerPrefs.HasKey(_isRequiredKey))
            {
                return false;
            }
            return LdoePlayerPrefs.GetInt(_isRequiredKey, 0) == 1;
        }

        // PORTED_RVA: 0x58090a8
        public void SetIsRequired(bool isRequired)
        {
            LdoePlayerPrefs.SetInt(_isRequiredKey, isRequired ? 1 : 0);
        }

        // PORTED_RVA: 0x5809114
        public void SetTempEmail(string email)
        {
            _tempEmail = email;
            IsEditing = true;
        }

        // PORTED_RVA: 0x5809138
        public string GetTempEmail()
        {
            return _tempEmail;
        }

        // PORTED_RVA: 0x5809140
        public void ResetTempEmail()
        {
            _tempEmail = "";
            IsEditing = false;
        }

        // PORTED_RVA: 0x5809194
        public void Dispose()
        {
            _tempEmail = string.Empty;
            IsEditing = false;
        }
    }
}
