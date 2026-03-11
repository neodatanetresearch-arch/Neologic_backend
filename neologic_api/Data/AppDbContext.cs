using Microsoft.EntityFrameworkCore;
using NeologicApi.Models;

namespace NeologicApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Trade> Trades => Set<Trade>();
    public DbSet<BotSession> BotSessions => Set<BotSession>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<GlobalSetting> GlobalSettings => Set<GlobalSetting>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();
    public DbSet<SupportTicket> SupportTickets => Set<SupportTicket>();
    public DbSet<TicketReply> TicketReplies => Set<TicketReply>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.HasIndex(u => u.Email).IsUnique();
            e.HasIndex(u => u.Phone).IsUnique();
            e.HasIndex(u => u.Role);
        });
        modelBuilder.Entity<Trade>(e => { e.HasIndex(t => t.UserId); e.HasIndex(t => t.Symbol); e.HasIndex(t => t.Status); });
        modelBuilder.Entity<BotSession>(e => e.HasIndex(s => s.UserId));
        modelBuilder.Entity<AuditLog>(e =>
        {
            e.HasIndex(a => a.AdminId);
            e.HasIndex(a => a.TargetUserId);
            e.HasIndex(a => a.Timestamp);
        });
        modelBuilder.Entity<Notification>(e =>
        {
            e.HasIndex(n => n.UserId);
            e.HasIndex(n => new { n.UserId, n.IsRead });
        });
        modelBuilder.Entity<ChatMessage>(e => e.HasIndex(c => c.UserId));
        modelBuilder.Entity<SupportTicket>(e =>
        {
            e.HasIndex(t => t.UserId);
            e.HasIndex(t => t.Status);
            e.HasIndex(t => t.CreatedAt);
        });
        modelBuilder.Entity<TicketReply>(e =>
        {
            e.HasIndex(r => r.TicketId);
            e.HasIndex(r => r.UserId);
        });
    }
}
