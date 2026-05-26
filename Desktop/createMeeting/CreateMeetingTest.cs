using System;
using Microsoft.EntityFrameworkCore;
using Xunit;

public class CommitteeMeetingTests
{
    // ÃÏÇÉ ãÓÇÚÏÉ áÅäÔÇÁ DbContext ÌÏíÏ ÈÈíÆÉ äÙíİÉ
    private AppDbContext GetEmptyDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()) // ÇÓã İÑíÏ áßá ÇÎÊÈÇÑ
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public void CreateMeeting_ValidData_AddsMeetingToDatabase()
    {
        // Arrange
        using var context = GetEmptyDbContext();
        // ÅÖÇİÉ áÌäÉ ãæÌæÏÉ ãÓÈŞÇğ
        var committee = new JuryCommittee { CommittedId = 1, Type = "ÑÓÇáÉ ãÇÌÓÊíÑ" };
        context.JuryCommittees.Add(committee);
        context.SaveChanges();

        var meeting = new CommitteeMeeting
        {
            CommittedId = 1,
            MeetingDate = DateTime.Now.AddDays(5),
            Location = "ŞÇÚÉ ÇáãäÇŞÔÇÊ",
            Agenda = "ãäÇŞÔÉ ÇáİÕá ÇáÃæá"
        };

        // Act
        meeting.CreateMeeting(context);

        // Assert
        var savedMeeting = context.CommitteeMeetings.FirstOrDefault(m => m.CommittedId == 1);
        Assert.NotNull(savedMeeting);
        Assert.Equal("ŞÇÚÉ ÇáãäÇŞÔÇÊ", savedMeeting.Location);
        Assert.Equal("ãäÇŞÔÉ ÇáİÕá ÇáÃæá", savedMeeting.Agenda);
        Assert.Equal(meeting.MeetingDate, savedMeeting.MeetingDate);
        Assert.True(savedMeeting.MeetingId > 0); // ÇáÊÃßÏ ãä ÊæáíÏ ÇáãİÊÇÍ
    }

    [Fact]
    public void CreateMeeting_InvalidCommitteeId_ThrowsArgumentException()
    {
        // Arrange
        using var context = GetEmptyDbContext();
        var meeting = new CommitteeMeeting { CommittedId = 0, Location = "ÛÑİÉ Ã", MeetingDate = DateTime.Now };

        // Act & Assert
        var ex = Assert.Throws<ArgumentException>(() => meeting.CreateMeeting(context));
        Assert.Contains("ãÚÑİ ÇááÌäÉ (CommittedId) ÛíÑ ÕÇáÍ", ex.Message);
    }

    [Fact]
    public void CreateMeeting_EmptyLocation_ThrowsArgumentException()
    {
        // Arrange
        using var context = GetEmptyDbContext();
        context.JuryCommittees.Add(new JuryCommittee { CommittedId = 1 });
        context.SaveChanges();

        var meeting = new CommitteeMeeting { CommittedId = 1, Location = "", MeetingDate = DateTime.Now };

        // Act & Assert
        var ex = Assert.Throws<ArgumentException>(() => meeting.CreateMeeting(context));
        Assert.Contains("íÌÈ ÊÍÏíÏ ãßÇä ÇáÇÌÊãÇÚ", ex.Message);
    }

    [Fact]
    public void CreateMeeting_DefaultMeetingDate_ThrowsArgumentException()
    {
        // Arrange
        using var context = GetEmptyDbContext();
        context.JuryCommittees.Add(new JuryCommittee { CommittedId = 1 });
        context.SaveChanges();

        var meeting = new CommitteeMeeting { CommittedId = 1, Location = "ŞÇÚÉ", MeetingDate = default };

        // Act & Assert
        var ex = Assert.Throws<ArgumentException>(() => meeting.CreateMeeting(context));
        Assert.Contains("íÌÈ ÊÍÏíÏ ÊÇÑíÎ ÇáÇÌÊãÇÚ", ex.Message);
    }
    [Fact]
    public void CreateMeeting_CommitteeNotFound_ThrowsInvalidOperationException()
    {
        // Arrange
        using var context = GetEmptyDbContext();
        // áã äÖİ Ãí áÌäÉ ÈÇáãÚÑİ 99
        var meeting = new CommitteeMeeting
        {
            CommittedId = 99,
            MeetingDate = DateTime.Now,
            Location = "ŞÇÚÉ"
        };

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() => meeting.CreateMeeting(context));
        Assert.Contains($"áÇ ÊæÌÏ áÌäÉ ÈÇáãÚÑİ 99", ex.Message);
    }
}