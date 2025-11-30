using Microsoft.EntityFrameworkCore;
using back.Domain;

namespace back.Repository
{
    public class AppDbContext: DbContext
    {
        public DbSet<User> Users { get; set; } = null!; // Коллекция сущностей для запроса из БД
        public DbSet<Todo> Todos { get; set; } = null!;
        public AppDbContext(DbContextOptions<AppDbContext> options): base(options) // Базовый конструктор с базовыми настройками
        {

        }
        // Нстройки всех таблиц, их взаимодействия
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("public");
            // Описываем сущность User (каждое поле и что это такое)
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("users"); // Сущность User из таблицы User БД
                entity.HasKey(u => u.Id); // Первичный ключ Id
                
                entity.Property(u => u.Id)
                .HasColumnName("id") // Id соотв. полю Id в БД
                .ValueGeneratedOnAdd(); // когда добавляем нового User, это значение генерируется
                
                entity.Property(u => u.Login)
                .HasColumnName("Login")
                .HasMaxLength(100) // Максимальное кол-во символов логина
                .IsRequired(); // не null

                entity.Property(u => u.Password)
                .HasColumnName("password")
                .IsRequired();

                entity.HasIndex(u => u.Login)
                .IsUnique() // Login уникальный (условие в БД)
                .HasDatabaseName("user_unique"); // Название из БД
            });

            // Описываем сущность Todo (каждое поле и что это такое)
            modelBuilder.Entity<Todo>(entity => 
            {
                entity.ToTable("todos");
                entity.HasKey(t => t.Id);

                entity.Property(t => t.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

                entity.Property(t => t.Name)
                .HasColumnName("name")
                .HasMaxLength(255)
                .IsRequired();

                entity.Property(t => t.Description)
                .HasColumnName("description"); // Больше никаких ограничений нет

                entity.Property(t => t.IsCompleted)
                .HasColumnName("iscompleted")
                .HasDefaultValue(false)
                .IsRequired(); // не null
                                
                entity.Property(t => t.UserId)
                .HasColumnName("userid")
                .IsRequired();

                // Внешний ключ
                entity.HasOne(t => t.User) 
                .WithMany(u => u.Todos) // Один (user) к многим (todo)
                .HasForeignKey(t => t.UserId) // С внешним ключом UserId
                .HasConstraintName("todos_user_fk") // название внешнего ключа
                .OnDelete(DeleteBehavior.Cascade); // с каскадным удалением (каскадное обновление не пишем)
            });
        }
    }
}

/* Создание таблиц в PgAdmin4
 
CREATE TABLE users (
	id serial NOT NULL,
	login varchar(100) NOT NULL,
	"password" varchar NOT NULL,
	CONSTRAINT users_pk PRIMARY KEY (id),
	CONSTRAINT users_unique UNIQUE (login)
);

CREATE TABLE todos (
	id serial NOT NULL,
	"name" varchar(255) NOT NULL,
	description text NULL,
	iscompleted bool DEFAULT false NOT NULL,
	userid integer NOT NULL,
	CONSTRAINT todos_pk PRIMARY KEY (id),
	CONSTRAINT todos_users_fk FOREIGN KEY (userid) REFERENCES users(id) ON DELETE CASCADE ON UPDATE CASCADE
);
*/
