namespace ECommerce.Core.Services
{
    public sealed class ProductSpecService : IProductSpecService
    {
        public string GenerateCode(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Ürün adı boş olamaz.", nameof(name));

            var clean = name
                .Replace("İ", "I").Replace("ı", "i")
                .Replace("Ğ", "G").Replace("ğ", "g")
                .Replace("Ü", "U").Replace("ü", "u")
                .Replace("Ş", "S").Replace("ş", "s")
                .Replace("Ö", "O").Replace("ö", "o")
                .Replace("Ç", "C").Replace("ç", "c")
                .Replace(" ", "-")
                .Replace("&", "AND")
                .Replace("/", "-")
                .Replace("\\", "-");

            var sb = new System.Text.StringBuilder();
            foreach (char c in clean.ToUpperInvariant())
            {
                if ((c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '-')
                    sb.Append(c);
            }

            while (sb.ToString().Contains("--"))
                sb.Replace("--", "-");

            var result = sb.ToString().Trim('-');
            if (string.IsNullOrEmpty(result))
                result = "PRODUCT";

            var code = "PS-" + result;
            return code.Length <= 30 ? code : code[..30];
        }

        // Bonus: Tekrar kontrolü için
        public async Task<bool> IsCodeUniqueAsync(string code, CancellationToken ct = default)
        {
            // repository inject edilip kontrol edilir
            // bu kısmı ileride ekleriz
            return await Task.FromResult(true);
        }
    }
}