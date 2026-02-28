using Finance.Modules.Ledgers.Domain.Banks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Modules.Ledgers.Infrastructure.Accounts;

internal sealed class BankConfiguration : IEntityTypeConfiguration<Bank>
{
    public static readonly Guid BancoDoBrasilId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid BancoDaAmazoniaId = Guid.Parse("90000000-0000-0000-0000-000000000003");
    public static readonly Guid BancoDoNordesteId = Guid.Parse("90000000-0000-0000-0000-000000000004");
    public static readonly Guid BanestesId = Guid.Parse("90000000-0000-0000-0000-000000000021");
    public static readonly Guid CaixaId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    public static readonly Guid BradescoId = Guid.Parse("33333333-3333-3333-3333-333333333333");
    public static readonly Guid ItauId = Guid.Parse("44444444-4444-4444-4444-444444444444");
    public static readonly Guid SantanderId = Guid.Parse("55555555-5555-5555-5555-555555555555");
    public static readonly Guid NubankId = Guid.Parse("66666666-6666-6666-6666-666666666666");
    public static readonly Guid BanrisulId = Guid.Parse("90000000-0000-0000-0000-000000000041");
    public static readonly Guid BrbId = Guid.Parse("90000000-0000-0000-0000-000000000070");
    public static readonly Guid InterId = Guid.Parse("77777777-7777-7777-7777-777777777777");
    public static readonly Guid AilosId = Guid.Parse("90000000-0000-0000-0000-000000000085");
    public static readonly Guid AgibankId = Guid.Parse("90000000-0000-0000-0000-000000000121");
    public static readonly Guid CresolId = Guid.Parse("90000000-0000-0000-0000-000000000133");
    public static readonly Guid UnicredId = Guid.Parse("90000000-0000-0000-0000-000000000136");
    public static readonly Guid StoneId = Guid.Parse("90000000-0000-0000-0000-000000000197");
    public static readonly Guid BtgId = Guid.Parse("90000000-0000-0000-0000-000000000208");
    public static readonly Guid OriginalId = Guid.Parse("90000000-0000-0000-0000-000000000212");
    public static readonly Guid Bs2Id = Guid.Parse("90000000-0000-0000-0000-000000000218");
    public static readonly Guid AbcBrasilId = Guid.Parse("90000000-0000-0000-0000-000000000246");
    public static readonly Guid PagbankId = Guid.Parse("90000000-0000-0000-0000-000000000290");
    public static readonly Guid BmgId = Guid.Parse("90000000-0000-0000-0000-000000000318");
    public static readonly Guid MercadoPagoId = Guid.Parse("90000000-0000-0000-0000-000000000323");
    public static readonly Guid C6Id = Guid.Parse("90000000-0000-0000-0000-000000000336");
    public static readonly Guid MercantilId = Guid.Parse("90000000-0000-0000-0000-000000000389");
    public static readonly Guid SafraId = Guid.Parse("90000000-0000-0000-0000-000000000422");
    public static readonly Guid PanId = Guid.Parse("90000000-0000-0000-0000-000000000623");
    public static readonly Guid RendimentoId = Guid.Parse("90000000-0000-0000-0000-000000000633");
    public static readonly Guid VotorantimId = Guid.Parse("90000000-0000-0000-0000-000000000655");
    public static readonly Guid DaycovalId = Guid.Parse("90000000-0000-0000-0000-000000000707");
    public static readonly Guid SicrediId = Guid.Parse("90000000-0000-0000-0000-000000000748");
    public static readonly Guid SicoobId = Guid.Parse("90000000-0000-0000-0000-000000000756");

    public void Configure(EntityTypeBuilder<Bank> builder)
    {
        builder.ToTable("banks");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id");

        builder.Property(x => x.Code)
            .HasColumnName("code")
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.IsActive)
            .HasColumnName("is_active")
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .IsRequired();

        builder.HasIndex(x => x.Code).IsUnique();

        builder.HasData(
            new
            {
                Id = BancoDoBrasilId,
                Code = "001",
                Name = "Banco do Brasil",
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 2, 25, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = BancoDaAmazoniaId,
                Code = "003",
                Name = "Banco da Amazonia",
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 2, 25, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = BancoDoNordesteId,
                Code = "004",
                Name = "Banco do Nordeste do Brasil",
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 2, 25, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = BanestesId,
                Code = "021",
                Name = "Banestes",
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 2, 25, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = CaixaId,
                Code = "104",
                Name = "Caixa Economica Federal",
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 2, 25, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = BradescoId,
                Code = "237",
                Name = "Bradesco",
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 2, 25, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = ItauId,
                Code = "341",
                Name = "Itau Unibanco",
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 2, 25, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = SantanderId,
                Code = "033",
                Name = "Santander",
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 2, 25, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = NubankId,
                Code = "260",
                Name = "Nu Pagamentos (Nubank)",
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 2, 25, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = BanrisulId,
                Code = "041",
                Name = "Banrisul",
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 2, 25, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = BrbId,
                Code = "070",
                Name = "BRB - Banco de Brasilia",
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 2, 25, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = InterId,
                Code = "077",
                Name = "Banco Inter",
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 2, 25, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = AilosId,
                Code = "085",
                Name = "Ailos - Cooperativa Central",
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 2, 25, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = AgibankId,
                Code = "121",
                Name = "Agibank",
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 2, 25, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = CresolId,
                Code = "133",
                Name = "Cresol",
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 2, 25, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = UnicredId,
                Code = "136",
                Name = "Unicred do Brasil",
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 2, 25, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = StoneId,
                Code = "197",
                Name = "Stone Pagamentos",
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 2, 25, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = BtgId,
                Code = "208",
                Name = "BTG Pactual",
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 2, 25, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = OriginalId,
                Code = "212",
                Name = "Banco Original",
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 2, 25, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = Bs2Id,
                Code = "218",
                Name = "Banco BS2",
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 2, 25, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = AbcBrasilId,
                Code = "246",
                Name = "Banco ABC Brasil",
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 2, 25, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = PagbankId,
                Code = "290",
                Name = "PagBank",
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 2, 25, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = BmgId,
                Code = "318",
                Name = "Banco BMG",
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 2, 25, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = MercadoPagoId,
                Code = "323",
                Name = "Mercado Pago",
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 2, 25, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = C6Id,
                Code = "336",
                Name = "Banco C6",
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 2, 25, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = MercantilId,
                Code = "389",
                Name = "Banco Mercantil do Brasil",
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 2, 25, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = SafraId,
                Code = "422",
                Name = "Banco Safra",
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 2, 25, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = PanId,
                Code = "623",
                Name = "Banco PAN",
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 2, 25, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = RendimentoId,
                Code = "633",
                Name = "Banco Rendimento",
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 2, 25, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = VotorantimId,
                Code = "655",
                Name = "Banco Votorantim",
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 2, 25, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = DaycovalId,
                Code = "707",
                Name = "Banco Daycoval",
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 2, 25, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = SicrediId,
                Code = "748",
                Name = "Sicredi",
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 2, 25, 0, 0, 0, DateTimeKind.Utc)
            },
            new
            {
                Id = SicoobId,
                Code = "756",
                Name = "Sicoob",
                IsActive = true,
                CreatedAtUtc = new DateTime(2026, 2, 25, 0, 0, 0, DateTimeKind.Utc)
            });
    }
}
