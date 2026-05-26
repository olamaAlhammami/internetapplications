using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class CommitteeMeeting
{
    [Key]
    public int MeetingId { get; set; }

    [ForeignKey("JuryCommittee")]
    public int CommittedId { get; set; }

    public DateTime MeetingDate { get; set; }
    public string? Location { get; set; }
    public string? Agenda { get; set; }
    public string? MinutesFile { get; set; }

    public virtual JuryCommittee? Committee { get; set; }

    public void CreateMeeting(AppDbContext context)
    {
        // «· Õﬁﬁ „‰ ’Õ… «·»Ì«‰«  «·„ÿ·Ê»…
        if (CommittedId <= 0)
            throw new ArgumentException("„⁄—› «··Ã‰… (CommittedId) €Ì— ’«·Õ.");

        if (MeetingDate == default)
            throw new ArgumentException("ÌÃ»  ÕœÌœ  «—ÌŒ «·«Ã „«⁄.");

        if (string.IsNullOrWhiteSpace(Location))
            throw new ArgumentException("ÌÃ»  ÕœÌœ „ﬂ«‰ «·«Ã „«⁄.");

        // «· √ﬂœ „‰ ÊÃÊœ «··Ã‰… «·„— »ÿ… ›Ì ﬁ«⁄œ… «·»Ì«‰« 
        var committee = context.JuryCommittees.Find(CommittedId);
        if (committee == null)
            throw new InvalidOperationException($"·«  ÊÃœ ·Ã‰… »«·„⁄—› {CommittedId}.");

        // ≈÷«›… «·ﬂÌ«‰ «·Õ«·Ì ≈·Ï „Ã„Ê⁄… CommitteeMeetings ÊÕ›Ÿ «· €ÌÌ—« 
        context.CommitteeMeetings.Add(this);
        context.SaveChanges();
    }
}

public class Program
{
    public static void Main()
    {
        var meeting = new CommitteeMeeting
        {
            CommittedId = 5,
            MeetingDate = DateTime.Now.AddDays(7),
            Location = "€—›… «·«Ã „«⁄«  A",
            Agenda = "„‰«ﬁ‘… Œÿ… «·»ÕÀ"
        };

        using (var context = new AppDbContext())
        {
            meeting.CreateMeeting(context);
            Console.WriteLine($" „ ≈‰‘«¡ «·«Ã „«⁄ »—ﬁ„ {meeting.MeetingId}");
        }
    }
}

