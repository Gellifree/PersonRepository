using Microsoft.EntityFrameworkCore;
using PersonRepository.Data;
using PersonRepository.Models;

namespace PersonRepository.Services;

public class PersonService : IPersonService
{
    private readonly ApplicationDbContext _db;

    public PersonService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<Person>> GetPeopleAsync()
    {
        return await _db.People
            .Include(p => p.PersonSkills)
                .ThenInclude(ps => ps.Skill)
            .ToListAsync();
    }

    public async Task<List<Skill>> GetSkillsAsync()
    {
        return await _db.Skills
            .Include(s => s.PersonSkills)
                .ThenInclude(ps => ps.Person)
            .ToListAsync();
    }

    public async Task AddPersonAsync(string name, string team)
    {
        var p = new Person { Name = name, Team = team };
        _db.People.Add(p);
        await _db.SaveChangesAsync();
    }

    public async Task AddSkillAsync(string name)
    {
        var s = new Skill { Name = name };
        _db.Skills.Add(s);
        await _db.SaveChangesAsync();
    }

    public async Task AddSkillToPersonAsync(int personId, string skillName)
    {
        var normalizedName = skillName.Trim();
        if (string.IsNullOrWhiteSpace(normalizedName)) return;

        var personExists = await _db.People.AnyAsync(person => person.Id == personId);
        if (!personExists) return;

        var skill = await _db.Skills.FirstOrDefaultAsync(existing => existing.Name == normalizedName);
        if (skill == null)
        {
            skill = new Skill { Name = normalizedName };
            _db.Skills.Add(skill);
            await _db.SaveChangesAsync();
        }

        var alreadyAssigned = await _db.PersonSkills.AnyAsync(record =>
            record.PersonId == personId && record.SkillId == skill.Id);
        if (!alreadyAssigned)
        {
            _db.PersonSkills.Add(new PersonSkill
            {
                PersonId = personId,
                SkillId = skill.Id,
                HelpedAt = DateTime.Now
            });
            await _db.SaveChangesAsync();
        }
    }

    public async Task RemoveSkillFromPersonAsync(int personId, int skillId)
    {
        var records = _db.PersonSkills.Where(record =>
            record.PersonId == personId && record.SkillId == skillId);
        _db.PersonSkills.RemoveRange(records);
        await _db.SaveChangesAsync();
    }

    public async Task RecordHelpAsync(int personId, int skillId, DateTime when, string? notes)
    {
        var record = new PersonSkill
        {
            PersonId = personId,
            SkillId = skillId,
            HelpedAt = when,
            Notes = notes
        };
        _db.PersonSkills.Add(record);
        await _db.SaveChangesAsync();
    }

    public async Task<List<PersonSkill>> GetHelpRecordsAsync()
    {
        return await _db.PersonSkills
            .Include(ps => ps.Person)
            .Include(ps => ps.Skill)
            .OrderByDescending(ps => ps.HelpedAt)
            .ToListAsync();
    }

    public async Task<List<PersonSkill>> GetHelpRecordsBySkillAsync(int skillId)
    {
        return await _db.PersonSkills
            .Where(ps => ps.SkillId == skillId)
            .Include(ps => ps.Person)
            .Include(ps => ps.Skill)
            .OrderByDescending(ps => ps.HelpedAt)
            .ToListAsync();
    }

    public async Task UpdatePersonAsync(int personId, string name, string team)
    {
        var person = await _db.People.FindAsync(personId);
        if (person == null) return;
        person.Name = name;
        person.Team = team;
        _db.People.Update(person);
        await _db.SaveChangesAsync();
    }

    public async Task DeletePersonAsync(int personId)
    {
        // Remove any related PersonSkill records first to be explicit
        var related = _db.PersonSkills.Where(ps => ps.PersonId == personId);
        _db.PersonSkills.RemoveRange(related);

        var person = await _db.People.FindAsync(personId);
        if (person != null)
        {
            _db.People.Remove(person);
        }

        await _db.SaveChangesAsync();
    }

    public async Task UpdatePersonSkillAsync(int personSkillId, string? notes, DateTime? helpedAt = null)
    {
        var rec = await _db.PersonSkills.FindAsync(personSkillId);
        if (rec == null) return;
        rec.Notes = notes;
        if (helpedAt.HasValue)
            rec.HelpedAt = helpedAt.Value;
        _db.PersonSkills.Update(rec);
        await _db.SaveChangesAsync();
    }
}
