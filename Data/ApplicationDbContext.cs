using Microsoft.EntityFrameworkCore;
using PersonRepository.Models;

namespace PersonRepository.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Person> People { get; set; } = null!;
    public DbSet<Skill> Skills { get; set; } = null!;
    public DbSet<PersonSkill> PersonSkills { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Person>()
            .Property(p => p.Team)
            .HasDefaultValue(string.Empty);

        // Use surrogate key for PersonSkill. Avoid composite key including DateTime (HelpedAt)
        // which can cause tracking collisions when attaching or adding entries.
        modelBuilder.Entity<PersonSkill>()
            .HasKey(ps => ps.Id);

        modelBuilder.Entity<PersonSkill>()
            .HasOne(ps => ps.Person)
            .WithMany(p => p.PersonSkills)
            .HasForeignKey(ps => ps.PersonId);

        // Cascade delete person -> personskills
        modelBuilder.Entity<PersonSkill>()
            .HasOne(ps => ps.Person)
            .WithMany(p => p.PersonSkills)
            .HasForeignKey(ps => ps.PersonId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PersonSkill>()
            .HasOne(ps => ps.Skill)
            .WithMany(s => s.PersonSkills)
            .HasForeignKey(ps => ps.SkillId);

        // Cascade delete skill -> personskills
        modelBuilder.Entity<PersonSkill>()
            .HasOne(ps => ps.Skill)
            .WithMany(s => s.PersonSkills)
            .HasForeignKey(ps => ps.SkillId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
