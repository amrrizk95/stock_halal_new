using HalalStocks.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HalalStocks.Data;

public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Stock> Stocks => Set<Stock>();
    public DbSet<StockCategory> StockCategories => Set<StockCategory>();
    public DbSet<Article> Articles => Set<Article>();
    public DbSet<StockIndex> StockIndices => Set<StockIndex>();
    public DbSet<CalculationSession> CalculationSessions => Set<CalculationSession>();
    public DbSet<CalculationEntry>   CalculationEntries  => Set<CalculationEntry>();
    public DbSet<ZakatRecord>              ZakatRecords             => Set<ZakatRecord>();
    public DbSet<GoldPriceSnapshot>        GoldPriceSnapshots       => Set<GoldPriceSnapshot>();
    public DbSet<FinancialStatementType>   FinancialStatementTypes  => Set<FinancialStatementType>();
    public DbSet<StockFinancialReview>     StockFinancialReviews    => Set<StockFinancialReview>();
    public DbSet<PortfolioInfoSection>     PortfolioInfoSections    => Set<PortfolioInfoSection>();
    public DbSet<PortfolioRequest>         PortfolioRequests        => Set<PortfolioRequest>();
    public DbSet<SiteSettings>             SiteSettings             => Set<SiteSettings>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Stock>().Property(s => s.PurificationRatio).HasPrecision(5, 2);
        builder.Entity<Stock>().Property(s => s.ProhibitedIncomeRatio).HasPrecision(5, 2);
        builder.Entity<Stock>().Property(s => s.NonShariahInvestmentRatio).HasPrecision(5, 2);
        builder.Entity<Stock>().Property(s => s.NonShariahObligationsRatio).HasPrecision(5, 2);
        builder.Entity<Stock>().Property(s => s.LiquidAssetsRatio).HasPrecision(5, 2);

        builder.Entity<Stock>()
            .HasMany(s => s.Indices)
            .WithMany(i => i.Stocks)
            .UsingEntity(j => j.ToTable("StockStockIndex"));

        foreach (var prop in new[] {
            builder.Entity<CalculationSession>().Property(e => e.TotalProfit),
            builder.Entity<CalculationSession>().Property(e => e.TotalPurification) })
            prop.HasPrecision(18, 2);

        foreach (var prop in new[] {
            builder.Entity<CalculationEntry>().Property(e => e.Buy),
            builder.Entity<CalculationEntry>().Property(e => e.Sell),
            builder.Entity<CalculationEntry>().Property(e => e.Profit),
            builder.Entity<CalculationEntry>().Property(e => e.Ratio),
            builder.Entity<CalculationEntry>().Property(e => e.Purification) })
            prop.HasPrecision(18, 2);

        builder.Entity<StockFinancialReview>()
            .HasOne(r => r.Stock)
            .WithMany(s => s.FinancialReviews)
            .HasForeignKey(r => r.StockId)
            .OnDelete(DeleteBehavior.Cascade);

        foreach (var prop in new[] {
            builder.Entity<StockFinancialReview>().Property(e => e.ProhibitedIncomeRatio),
            builder.Entity<StockFinancialReview>().Property(e => e.NonShariahInvestmentRatio),
            builder.Entity<StockFinancialReview>().Property(e => e.NonShariahObligationsRatio),
            builder.Entity<StockFinancialReview>().Property(e => e.LiquidAssetsRatio) })
            prop.HasPrecision(5, 2);

        builder.Entity<PortfolioRequest>().Property(e => e.InvestmentCapital).HasPrecision(18, 2);

        builder.Entity<GoldPriceSnapshot>().Property(e => e.PriceGram21K).HasPrecision(18, 4);
        builder.Entity<GoldPriceSnapshot>().HasIndex(e => e.PriceDate).IsUnique();

        var zakatEntity = builder.Entity<ZakatRecord>();
        zakatEntity.Property(e => e.CashBalance).HasPrecision(18, 2);
        zakatEntity.Property(e => e.StocksMarketValue).HasPrecision(18, 2);
        zakatEntity.Property(e => e.TotalPortfolio).HasPrecision(18, 2);
        zakatEntity.Property(e => e.GoldGramPrice21K).HasPrecision(18, 2);
        zakatEntity.Property(e => e.NisabValue).HasPrecision(18, 2);
        zakatEntity.Property(e => e.ZakatAmount).HasPrecision(18, 2);
        zakatEntity.Property(e => e.ZakatRate).HasPrecision(18, 2);
    }
}
