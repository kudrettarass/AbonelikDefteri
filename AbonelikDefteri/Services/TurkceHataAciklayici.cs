using Microsoft.AspNetCore.Identity;

namespace AbonelikDefteri.Services;

public class TurkceHataAciklayici : IdentityErrorDescriber
{
    private const string KayitOlusturulamadi =
        "Bu bilgilerle hesap oluşturulamadı. Giriş yapmayı ya da başka bir e-posta adresini deneyin.";

    public override IdentityError DefaultError()
    {
        return new IdentityError { Code = nameof(DefaultError), Description = "Bir hata oluştu. Lütfen tekrar deneyin." };
    }

    public override IdentityError PasswordTooShort(int length)
    {
        return new IdentityError { Code = nameof(PasswordTooShort), Description = $"Parola en az {length} karakter olmalı." };
    }

    public override IdentityError PasswordRequiresUniqueChars(int uniqueChars)
    {
        return new IdentityError { Code = nameof(PasswordRequiresUniqueChars), Description = $"Parolada en az {uniqueChars} farklı karakter olmalı." };
    }

    public override IdentityError DuplicateUserName(string userName)
    {
        return new IdentityError { Code = nameof(DuplicateUserName), Description = KayitOlusturulamadi };
    }

    public override IdentityError DuplicateEmail(string email)
    {
        return new IdentityError { Code = nameof(DuplicateEmail), Description = KayitOlusturulamadi };
    }

    public override IdentityError InvalidEmail(string? email)
    {
        return new IdentityError { Code = nameof(InvalidEmail), Description = "Geçerli bir e-posta adresi girin." };
    }

    public override IdentityError InvalidUserName(string? userName)
    {
        return new IdentityError { Code = nameof(InvalidUserName), Description = "Geçerli bir e-posta adresi girin." };
    }
}