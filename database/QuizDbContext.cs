using Microsoft.EntityFrameworkCore;
using Online_Quiz_and_Assessment_System_Backend.Models.Datas;

namespace Online_Quiz_and_Assessment_System_Backend.Database;

public sealed class QuizDbContext(DbContextOptions<QuizDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<QuestionTopic> QuestionTopics => Set<QuestionTopic>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<Quiz> Quizzes => Set<Quiz>();
    public DbSet<QuizQuestion> QuizQuestions => Set<QuizQuestion>();
    public DbSet<Class> Classes => Set<Class>();
    public DbSet<ClassMember> ClassMembers => Set<ClassMember>();
    public DbSet<QuizAssignment> QuizAssignments => Set<QuizAssignment>();
    public DbSet<QuizAssignmentStudent> QuizAssignmentStudents => Set<QuizAssignmentStudent>();
    public DbSet<AssignmentQuestion> AssignmentQuestions => Set<AssignmentQuestion>();
    public DbSet<AssignmentOption> AssignmentOptions => Set<AssignmentOption>();
    public DbSet<QuizAttempt> QuizAttempts => Set<QuizAttempt>();
    public DbSet<AttemptAnswerOption> AttemptAnswerOptions => Set<AttemptAnswerOption>();
    public DbSet<QuizSubmission> QuizSubmissions => Set<QuizSubmission>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.HasDefaultSchema("dbo");
        var users = model.Entity<User>().ToTable("Users");
        users.Property(user => user.Username).HasMaxLength(100);
        users.Property(user => user.PasswordHash).HasMaxLength(512);
        users.Property(user => user.Role).HasMaxLength(10).IsUnicode(false);
        users.Property(user => user.PersonCode).HasMaxLength(50);
        users.HasIndex(user => user.PersonCode)
            .IsUnique()
            .HasFilter("[PersonCode] IS NOT NULL");
        users.Property(user => user.FullName).HasMaxLength(150);
        users.Property(user => user.Gender).HasMaxLength(20);
        users.Property(user => user.CreatedAt).HasPrecision(3).HasDefaultValueSql("SYSUTCDATETIME()");

        var topics = model.Entity<QuestionTopic>().ToTable("QuestionTopics");
        topics.Property(topic => topic.Name).HasMaxLength(150);
        topics.HasIndex(topic => new { topic.OwnerTeacherId, topic.Name }).IsUnique();
        topics.HasOne<User>().WithMany().HasForeignKey(topic => topic.OwnerTeacherId)
            .OnDelete(DeleteBehavior.NoAction);

        var questions = model.Entity<Question>().ToTable("Questions");
        questions.HasOne<QuestionTopic>().WithMany().HasForeignKey(question => question.TopicId)
            .OnDelete(DeleteBehavior.NoAction);
        questions.Property(question => question.Type).HasMaxLength(20).IsUnicode(false);
        questions.Property(question => question.CreatedAt).HasPrecision(3).HasDefaultValueSql("SYSUTCDATETIME()");
        questions.HasOne<User>().WithMany().HasForeignKey(question => question.OwnerTeacherId)
            .OnDelete(DeleteBehavior.NoAction);
        questions.HasMany(question => question.Options).WithOne().HasForeignKey(option => option.QuestionId)
            .OnDelete(DeleteBehavior.NoAction);
        model.Entity<QuestionOption>().ToTable("QuestionOptions");

        var quizzes = model.Entity<Quiz>().ToTable("Quizzes");
        quizzes.Property(quiz => quiz.Title).HasMaxLength(250);
        quizzes.Property(quiz => quiz.Status).HasMaxLength(20).IsUnicode(false);
        quizzes.Property(quiz => quiz.SubmissionDeadlineUtc).HasPrecision(3);
        quizzes.Property(quiz => quiz.CreatedAt).HasPrecision(3).HasDefaultValueSql("SYSUTCDATETIME()");
        quizzes.Property(quiz => quiz.UpdatedAt).HasPrecision(3).HasDefaultValueSql("SYSUTCDATETIME()");
        quizzes.HasOne<User>().WithMany().HasForeignKey(quiz => quiz.OwnerTeacherId)
            .OnDelete(DeleteBehavior.NoAction);
        quizzes.HasMany(quiz => quiz.Questions).WithOne().HasForeignKey(item => item.QuizId)
            .OnDelete(DeleteBehavior.NoAction);

        var quizQuestions = model.Entity<QuizQuestion>().ToTable("QuizQuestions");
        quizQuestions.HasKey(item => new { item.QuizId, item.QuestionId });
        quizQuestions.HasOne(item => item.Question).WithMany().HasForeignKey(item => item.QuestionId)
            .OnDelete(DeleteBehavior.NoAction);

        ConfigureClasses(model);
        ConfigureAssignments(model);
        ConfigureAttempts(model);

        var submissions = model.Entity<QuizSubmission>().ToTable("QuizSubmissions");
        submissions.Property(item => item.SubmittedAtUtc).HasPrecision(3);
        submissions.HasOne<QuizAttempt>().WithOne(attempt => attempt.Submission)
            .HasForeignKey<QuizSubmission>(item => item.AttemptId).OnDelete(DeleteBehavior.NoAction);
        submissions.HasMany(item => item.QuestionScores).WithOne().HasForeignKey(item => item.SubmissionId)
            .OnDelete(DeleteBehavior.NoAction);

        var scores = model.Entity<QuizSubmissionQuestionScore>().ToTable("QuizSubmissionQuestionScores");
        scores.HasKey(item => new { item.SubmissionId, item.AssignmentQuestionId });
        scores.HasOne<AssignmentQuestion>().WithMany().HasForeignKey(item => item.AssignmentQuestionId)
            .OnDelete(DeleteBehavior.NoAction);
    }

    private static void ConfigureClasses(ModelBuilder model)
    {
        var classes = model.Entity<Class>().ToTable("Classes");
        classes.Property(item => item.Name).HasMaxLength(150);
        classes.Property(item => item.CreatedAtUtc).HasPrecision(3).HasDefaultValueSql("SYSUTCDATETIME()");
        classes.HasOne<User>().WithMany().HasForeignKey(item => item.OwnerTeacherId)
            .OnDelete(DeleteBehavior.NoAction);
        classes.HasMany(item => item.Members).WithOne().HasForeignKey(member => member.ClassId)
            .OnDelete(DeleteBehavior.NoAction);

        var members = model.Entity<ClassMember>().ToTable("ClassMembers");
        members.HasKey(member => new { member.ClassId, member.StudentUserId });
        members.HasOne<User>().WithMany().HasForeignKey(member => member.StudentUserId)
            .OnDelete(DeleteBehavior.NoAction);
    }

    private static void ConfigureAssignments(ModelBuilder model)
    {
        var assignments = model.Entity<QuizAssignment>().ToTable("QuizAssignments");
        assignments.Property(item => item.Title).HasMaxLength(250);
        assignments.Property(item => item.ScoresReleasedAtUtc).HasPrecision(3);
        assignments.Property(item => item.SubmissionDeadlineUtc).HasPrecision(3);
        assignments.Property(item => item.PublishedAtUtc).HasPrecision(3).HasDefaultValueSql("SYSUTCDATETIME()");
        assignments.HasOne<Quiz>().WithMany().HasForeignKey(item => item.QuizId)
            .OnDelete(DeleteBehavior.NoAction);
        assignments.HasOne<Class>().WithMany().HasForeignKey(item => item.ClassId)
            .OnDelete(DeleteBehavior.NoAction);
        assignments.HasOne<User>().WithMany().HasForeignKey(item => item.OwnerTeacherId)
            .OnDelete(DeleteBehavior.NoAction);
        assignments.HasMany(item => item.Students).WithOne().HasForeignKey(student => student.AssignmentId)
            .OnDelete(DeleteBehavior.NoAction);
        assignments.HasMany(item => item.Questions).WithOne().HasForeignKey(question => question.AssignmentId)
            .OnDelete(DeleteBehavior.NoAction);

        var recipients = model.Entity<QuizAssignmentStudent>().ToTable("QuizAssignmentStudents");
        recipients.HasKey(student => new { student.AssignmentId, student.StudentUserId });
        recipients.HasOne<User>().WithMany().HasForeignKey(student => student.StudentUserId)
            .OnDelete(DeleteBehavior.NoAction);

        var questions = model.Entity<AssignmentQuestion>().ToTable("AssignmentQuestions");
        questions.HasAlternateKey(question => new { question.AssignmentId, question.Id });
        questions.HasIndex(question => new { question.AssignmentId, question.Position }).IsUnique();
        questions.Property(question => question.Type).HasMaxLength(20).IsUnicode(false);
        questions.HasMany(question => question.Options).WithOne().HasForeignKey(option => option.AssignmentQuestionId)
            .OnDelete(DeleteBehavior.NoAction);

        var options = model.Entity<AssignmentOption>().ToTable("AssignmentOptions");
        options.HasAlternateKey(option => new { option.AssignmentQuestionId, option.Id });
        options.HasIndex(option => new { option.AssignmentQuestionId, option.Position }).IsUnique();
    }

    private static void ConfigureAttempts(ModelBuilder model)
    {
        var attempts = model.Entity<QuizAttempt>().ToTable("QuizAttempts");
        attempts.HasAlternateKey(attempt => new { attempt.AssignmentId, attempt.Id });
        attempts.HasIndex(attempt => new { attempt.AssignmentId, attempt.StudentUserId }).IsUnique();
        attempts.Property(attempt => attempt.StartedAtUtc).HasPrecision(3);
        attempts.Property(attempt => attempt.ExpiresAtUtc).HasPrecision(3);
        attempts.HasOne<QuizAssignmentStudent>().WithMany()
            .HasForeignKey(attempt => new { attempt.AssignmentId, attempt.StudentUserId })
            .OnDelete(DeleteBehavior.NoAction);
        attempts.HasMany(attempt => attempt.Answers).WithOne()
            .HasForeignKey(answer => new { answer.AssignmentId, answer.AttemptId })
            .HasPrincipalKey(attempt => new { attempt.AssignmentId, attempt.Id })
            .OnDelete(DeleteBehavior.NoAction);

        var answers = model.Entity<AttemptAnswerOption>().ToTable("AttemptAnswerOptions");
        answers.HasKey(answer => new { answer.AttemptId, answer.AssignmentQuestionId, answer.AssignmentOptionId });
        answers.HasOne<AssignmentQuestion>().WithMany()
            .HasForeignKey(answer => new { answer.AssignmentId, answer.AssignmentQuestionId })
            .HasPrincipalKey(question => new { question.AssignmentId, question.Id })
            .OnDelete(DeleteBehavior.NoAction);
        answers.HasOne<AssignmentOption>().WithMany()
            .HasForeignKey(answer => new { answer.AssignmentQuestionId, answer.AssignmentOptionId })
            .HasPrincipalKey(option => new { option.AssignmentQuestionId, option.Id })
            .OnDelete(DeleteBehavior.NoAction);
    }
}
