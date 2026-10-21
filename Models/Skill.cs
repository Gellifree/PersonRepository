using System.Collections.Generic;

namespace PersonRepository.Models;

public class Skill
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    public ICollection<PersonSkill> PersonSkills { get; set; } = new List<PersonSkill>();
}
