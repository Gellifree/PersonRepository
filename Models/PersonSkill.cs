using System;

namespace PersonRepository.Models;

public class PersonSkill
{
    // Surrogate key to avoid EF Core tracking conflicts when multiple records
    // share natural keys or when DateTime granularity collides.
    public int Id { get; set; }
    public int PersonId { get; set; }
    public Person Person { get; set; } = null!;

    public int SkillId { get; set; }
    public Skill Skill { get; set; } = null!;

    // When this person helped with this skill
    public DateTime HelpedAt { get; set; }

    // Optional notes about what was done
    public string? Notes { get; set; }
}
