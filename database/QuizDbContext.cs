using Microsoft.EntityFrameworkCore;
using Online_Quiz_and_Assessment_System_Backend.Models.Datas;

namespace Online_Quiz_and_Assessment_System_Backend.Database;

public sealed class QuizDbContext(DbContextOptions<QuizDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<Quiz> Quizzes => Set<Quiz>();
    public DbSet<QuizQuestion> QuizQuestions => Set<QuizQuestion>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.HasDefaultSchema("dbo");
        var users = model.Entity<User>().ToTable("Users");
        users.Property(user => user.Username).HasMaxLength(100);
        users.Property(user => user.PasswordHash).HasMaxLength(512);
        users.Property(user => user.Role).HasMaxLength(10).IsUnicode(false);
        users.Property(user => user.PersonCode).HasMaxLength(50);
        users.Property(user => user.FullName).HasMaxLength(150);
        users.Property(user => user.Gender).HasMaxLength(20);
        users.Property(user => user.CreatedAt).HasPrecision(3).HasDefaultValueSql("SYSUTCDATETIME()");

        var questions = model.Entity<Question>().ToTable("Questions");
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
    }
}
