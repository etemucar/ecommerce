using ECommerce.Core.Model;

namespace ECommerce.Core.Seeding
{
    public static class InitialSeedData {
        public static readonly List<Status> Statuses = new()
        {
            new() { Id = 1, StatusType = "GENERAL", StatusCode = "CREATED", Name = "Oluşturuldu", Description = "Oluşturuldu" },
            new() { Id = 2, StatusType = "GENERAL", StatusCode = "DRAFT", Name = "Taslak", Description = "Taslak" },
            new() { Id = 3, StatusType = "GENERAL", StatusCode = "IN_PROGRESS", Name = "İşleniyor", Description = "İşleniyor" },
            new() { Id = 4, StatusType = "GENERAL", StatusCode = "PENDING", Name = "Beklemede", Description = "Beklemede" },
            new() { Id = 5, StatusType = "GENERAL", StatusCode = "ACTIVE", Name = "Kullanımda", Description = "Kullanımda" },
            new() { Id = 6, StatusType = "GENERAL", StatusCode = "COMPLETED", Name = "Tamamlandı", Description = "Tamamlandı" },
            new() { Id = 7, StatusType = "GENERAL", StatusCode = "SUSPENDED", Name = "Donduruldu", Description = "Donduruldu" },
            new() { Id = 8, StatusType = "GENERAL", StatusCode = "PASSIVE", Name = "Pasif", Description = "Pasif" },
            new() { Id = 9, StatusType = "GENERAL", StatusCode = "CANCELLED", Name = "İptal Edildi", Description = "İptal Edildi" },
            new() { Id = 10, StatusType = "GENERAL", StatusCode = "DELETED", Name = "Silindi", Description = "Silindi" },
            new() { Id = 11, StatusType = "GENERAL", StatusCode = "FAILED", Name = "Başarısız", Description = "Başarısız" },
            new() { Id = 12, StatusType = "GENERAL", StatusCode = "ARCHIVED", Name = "Arşivlendi", Description = "Arşivlendi" },
            new() { Id = 13, StatusType = "GENERAL", StatusCode = "INACTIVE", Name = "Kullanımda Değil", Description = "Kullanımda Değil" },
            new() { Id = 14, StatusType = "GENERAL", StatusCode = "CONFIRMED", Name = "Onaylandı", Description = "Onaylandı" },
            new() { Id = 15, StatusType = "GENERAL", StatusCode = "REJECTED", Name = "Reddedildi", Description = "Reddedildi" },
            new() { Id = 16, StatusType = "GENERAL", StatusCode = "EXPIRED", Name = "Süresi Doldu", Description = "Süresi Doldu" },
            new() { Id = 17, StatusType = "PAYMENT", StatusCode = "PENDINGPAYMENT", Name = "Ödeme Bekleniyır", Description = "Ödeme Bekleniyır" },
            new() { Id = 18, StatusType = "PAYMENT", StatusCode = "PROCESSING", Name = "İşleniyor", Description = "İşleniyor" },
            new() { Id = 19, StatusType = "PAYMENT", StatusCode = "PAID", Name = "Ödendi", Description = "Ödendi" },
            new() { Id = 20, StatusType = "PAYMENT", StatusCode = "AUTHORIZED", Name = "Provizyon Alındı", Description = "Provizyon Alındı" },
            new() { Id = 21, StatusType = "PAYMENT", StatusCode = "REFUNDED", Name = "İade Edildi", Description = "İade Edildi" },
            new() { Id = 22, StatusType = "PAYMENT", StatusCode = "PARTIALLY_REFUNDED", Name = "Kısmi İade Edildi", Description = "Kısmi İade Edildi" },
            new() { Id = 23, StatusType = "ORDER", StatusCode = "SHIPPED", Name = "Kargoya Verildi", Description = "Kargoya Verildi" },
            new() { Id = 24, StatusType = "ORDER", StatusCode = "DELIVERED", Name = "Teslim Edildi", Description = "Teslim Edildi" },
            new() { Id = 25, StatusType = "ORDER", StatusCode = "RETURNED", Name = "İade Edildi", Description = "İade Edildi" },
            new() { Id = 26, StatusType = "INTERACTION", StatusCode = "OPEN", Name = "Açık", Description = "Açık" },
            new() { Id = 27, StatusType = "INTERACTION", StatusCode = "CLOSED", Name = "Kapalı", Description = "Kapalı" },
            new() { Id = 28, StatusType = "INTERACTION", StatusCode = "ON_HOLD", Name = "Beklemerde", Description = "Beklemerde" },
            new() { Id = 29, StatusType = "INTERACTION", StatusCode = "RETURNED", Name = "İade Edildi", Description = "İade Edildi" }
        };

        public static readonly List<BusinessInterType> BusinessInterTypes = new()
        {
            new() { Id = 1, BusinessInterTypeCd = "QUOTE_CREATE", Description = "Teklif Oluşturuldu" },
            new() { Id = 2, BusinessInterTypeCd = "QUOTE_UPDATE", Description = "Teklif Güncellendi" },
            new() { Id = 3, BusinessInterTypeCd = "QUOTE_ACCEPT", Description = "Teklif Kabul Edildi" },
            new() { Id = 4, BusinessInterTypeCd = "ORDER_CREATE", Description = "Siariş Oluşturuldu" },
            new() { Id = 5, BusinessInterTypeCd = "ORDER_UPDATE", Description = "Sipariş Güncellendi" },
            new() { Id = 6, BusinessInterTypeCd = "ORDER_CANCEL", Description = "Sipariş İptal Edildi" },
            new() { Id = 7, BusinessInterTypeCd = "RETURN_REQUEST", Description = "İade Talebi" },
            new() { Id = 8, BusinessInterTypeCd = "RETURN_APPROVE", Description = "İade Kabul Edildi" },
            new() { Id = 9, BusinessInterTypeCd = "RETURN_RECEIVED", Description = "İade Ulaştı" },
            new() { Id = 10, BusinessInterTypeCd = "RETURN_REJECT", Description = "İade Reddedildi" },
            new() { Id = 11, BusinessInterTypeCd = "EXCHANGE_REQUEST", Description = "Değişim Talebi" },
            new() { Id = 12, BusinessInterTypeCd = "PAYMENT_REQUEST", Description = "Ödeme Talebi" },
            new() { Id = 13, BusinessInterTypeCd = "REFUND_REQUEST", Description = "Ödeme İtal Talebi" },
            new() { Id = 14, BusinessInterTypeCd = "PAYMENT_REMINDER", Description = "Ödeme Hatırlatması" },
            new() { Id = 15, BusinessInterTypeCd = "DISPUTE", Description = "Ödeme İtirazı" },
            new() { Id = 16, BusinessInterTypeCd = "INQUIRY", Description = "Bilgi Talebi" },
            new() { Id = 17, BusinessInterTypeCd = "COMPLAINT", Description = "Şikayet" },
            new() { Id = 18, BusinessInterTypeCd = "COMPLIMENT", Description = "Övgü" },
            new() { Id = 19, BusinessInterTypeCd = "COMMENT", Description = "Yorum" },
            new() { Id = 20, BusinessInterTypeCd = "SUPPORT_REQUEST", Description = "Destek Talebi" },
            new() { Id = 21, BusinessInterTypeCd = "SUBSCRIPTION_REQUEST", Description = "Abonelik Talebi" }
        };

        public static readonly List<Language> Languages = new()
        {
            new() { Id = 1, LanguageCd = "tr", Name = "Türkçe" },
            new() { Id = 2, LanguageCd = "en", Name = "English" }
        };

        public static readonly List<LocalizableFields> LocalizableFields = new()
        {
            new() { Id = 1, EntityType = "ProductSpec", EntityField = "Name" },
            new() { Id = 2, EntityType = "ProductSpec", EntityField = "Description" },
            new() { Id = 3, EntityType = "ProductCategory", EntityField = "Name" },
            new() { Id = 4, EntityType = "ProductCategory", EntityField = "Description" },
            new() { Id = 5, EntityType = "ProductCatalog", EntityField = "Name" },
            new() { Id = 6, EntityType = "ProductCatalog", EntityField = "Description" },
            new() { Id = 7, EntityType = "ProductSpec", EntityField = "Name" },
            new() { Id = 8, EntityType = "ProductSpec", EntityField = "Description" },
            new() { Id = 9, EntityType = "Status", EntityField = "Name" },
            new() { Id = 10, EntityType = "Status", EntityField = "Description" },
            new() { Id = 11, EntityType = "ShippingMethod", EntityField = "Name" },
            new() { Id = 12, EntityType = "ShippingMethod", EntityField = "Description" }
        };

        public static readonly List<Currency> Currencies = new()
        {
            new() { Id = 1, Code = "TRL", Name = "Türk Lirası", HtmlEntity = "&#8378;", DecimalSeparator = ",", ThousandSeparator = "." },
            new() { Id = 2, Code = "USD", Name = "US Dollar", HtmlEntity = "&dollar;", DecimalSeparator = ".", ThousandSeparator = "," },
            new() { Id = 3, Code = "EUR", Name = "Euro", HtmlEntity = "&euro;", DecimalSeparator = ",", ThousandSeparator = "." }
        };

        public static readonly List<PartyRoleType> PartyRoleTypes = new()
        {
            new() { Id = 1, PartyRoleTypeCd = "SITE_ADMIN", Name = "Site Yöneticis", Description = "Site Yöneticisi" },
            new() { Id = 2, PartyRoleTypeCd = "STORE_ADMIN", Name = "Mağaza Yöneticisi", Description = "Mağaza Yöneticisi" },
            new() { Id = 3, PartyRoleTypeCd = "USER", Name = "Uygulama Kullanıcısı", Description = "Uygulama Kullanıcısı" },
            new() { Id = 4, PartyRoleTypeCd = "CUSTOMER", Name = "Müşteri", Description = "Müşteri" },
            new() { Id = 5, PartyRoleTypeCd = "BILL__ACCOUNT", Name = "Fatura Hesabı", Description = "Fatura Hesabı" }
        };
    }

}