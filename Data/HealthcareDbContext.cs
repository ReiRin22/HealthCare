using HealthcareSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HealthcareSystem.Data
{
    // DbContext
    // アプリケーションとデータベースをつなぐ中心クラス
    // Entity Framework Core が DB 操作を管理する
    public class HealthcareDbContext : DbContext
    {
        // コンストラクタ
        // Program.cs で設定した DB 接続情報を受け取る
        public HealthcareDbContext(DbContextOptions<HealthcareDbContext> options)
            : base(options)
        {
        }

        // DbSets
        //ユーザー、患者、医師、予約、診療記録、処方箋テーブルを用意
        public DbSet<User> Users { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<MedicalRecord> MedicalRecords { get; set; }
        public DbSet<Prescription> Prescriptions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Table Names// C# クラス名 → DBテーブル名
            modelBuilder.Entity<User>().ToTable("Users");
            modelBuilder.Entity<Patient>().ToTable("Patients");
            modelBuilder.Entity<Doctor>().ToTable("Doctors");
            modelBuilder.Entity<Appointment>().ToTable("Appointments");
            modelBuilder.Entity<MedicalRecord>().ToTable("MedicalRecords");
            modelBuilder.Entity<Prescription>().ToTable("Prescriptions");

            // User -> Patient (1:1)
            // 1ユーザーは1患者
            // 患者テーブルに UserId 外部キーを持つ
            modelBuilder.Entity<User>()
                .HasOne(u => u.Patient)
                .WithOne(p => p.User)
                .HasForeignKey<Patient>(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            // 1ユーザーは1医師
            // User -> Doctor (1:1)
            modelBuilder.Entity<User>()
                .HasOne(u => u.Doctor)
                .WithOne(d => d.User)
                .HasForeignKey<Doctor>(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Patient -> Appointments (1:M)患者は複数予約を持てる
            modelBuilder.Entity<Patient>()
                .HasMany(p => p.Appointments)
                .WithOne(a => a.Patient)
                .HasForeignKey(a => a.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            // Doctor -> Appointments (1:M)医師は複数予約を担当できる
            // 医師削除を禁止（予約が存在する場合）
            modelBuilder.Entity<Doctor>()
                .HasMany(d => d.Appointments)
                .WithOne(a => a.Doctor)
                .HasForeignKey(a => a.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            // // 1予約 → 1診療記録
            // 予約削除 → 診療記録削除
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.MedicalRecord)
                .WithOne(m => m.Appointment)
                .HasForeignKey<MedicalRecord>(m => m.AppointmentId)
                .OnDelete(DeleteBehavior.Cascade);

            // MedicalRecord -> Prescriptions (1:M)
            // 診療記録は複数処方箋を持てる
            // 診療記録削除 → 処方箋削除
            modelBuilder.Entity<MedicalRecord>()
                .HasMany(m => m.Prescriptions)
                .WithOne(p => p.MedicalRecord)
                .HasForeignKey(p => p.MedicalRecordId)
                .OnDelete(DeleteBehavior.Cascade);

            // Patient -> Prescriptions (1:M)
            // 患者は複数の処方箋を持てる
            // 処方箋がある場合患者削除不可
            modelBuilder.Entity<Patient>()
                .HasMany(p => p.Prescriptions)
                .WithOne(r => r.Patient)
                .HasForeignKey(r => r.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            // Doctor -> Prescriptions (1:M)
            // 医師は複数の処方箋を発行できる
            modelBuilder.Entity<Doctor>()
                .HasMany(d => d.Prescriptions)
                .WithOne(r => r.Doctor)
                .HasForeignKey(r => r.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Patient -> MedicalRecords (1:M)
            // 患者は複数の診療記録を持つ
            // SQL Server の multiple cascade path エラー回避
            modelBuilder.Entity<Patient>()
                .HasMany(p => p.MedicalRecords)
                .WithOne(m => m.Patient)
                .HasForeignKey(m => m.PatientId)
                .OnDelete(DeleteBehavior.Restrict); // <--- Fix multiple cascade paths

            // Doctor -> MedicalRecords (1:M)
            // 医師は複数の診療記録を書く
            modelBuilder.Entity<Doctor>()
                .HasMany(d => d.MedicalRecords)
                .WithOne(m => m.Doctor)
                .HasForeignKey(m => m.DoctorId)
                .OnDelete(DeleteBehavior.Restrict); // <--- Fix multiple cascade paths

            // Fix decimal warning for ConsultationFee
            // decimal型の警告回避
            modelBuilder.Entity<Doctor>()
                .Property(d => d.ConsultationFee)
                .HasColumnType("decimal(18,2)");
        }

    }
}
