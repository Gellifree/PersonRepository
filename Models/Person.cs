using System.Collections.Generic;

namespace PersonRepository.Models;

public class Person
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Team { get; set; } = string.Empty;

    public ICollection<PersonSkill> PersonSkills { get; set; } = new List<PersonSkill>();
}
