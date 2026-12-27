using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Portfolio.Data;

#nullable disable

namespace Portfolio.Data.Migrations;

[DbContext(typeof(PortfolioDbContext))]
[Migration("20261227011920_UseComplexJsonCollections")]
partial class _20261227011920_UseComplexJsonCollections
{
    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
#pragma warning disable 612, 618
        modelBuilder.HasAnnotation("ProductVersion", "11.0.1");

        modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUser", b =>
            {
                b.Property<string>("Id")
                    .HasColumnType("TEXT");

                b.Property<int>("AccessFailedCount")
                    .HasColumnType("INTEGER");

                b.Property<string>("ConcurrencyStamp")
                    .IsConcurrencyToken()
                    .HasColumnType("TEXT");

                b.Property<string>("Email")
                    .HasMaxLength(256)
                    .HasColumnType("TEXT");

                b.Property<bool>("EmailConfirmed")
                    .HasColumnType("INTEGER");

                b.Property<bool>("LockoutEnabled")
                    .HasColumnType("INTEGER");

                b.Property<DateTimeOffset?>("LockoutEnd")
                    .HasColumnType("TEXT");

                b.Property<string>("NormalizedEmail")
                    .HasMaxLength(256)
                    .HasColumnType("TEXT");

                b.Property<string>("NormalizedUserName")
                    .HasMaxLength(256)
                    .HasColumnType("TEXT");

                b.Property<string>("PasswordHash")
                    .HasColumnType("TEXT");

                b.Property<string>("PhoneNumber")
                    .HasColumnType("TEXT");

                b.Property<bool>("PhoneNumberConfirmed")
                    .HasColumnType("INTEGER");

                b.Property<string>("SecurityStamp")
                    .HasColumnType("TEXT");

                b.Property<bool>("TwoFactorEnabled")
                    .HasColumnType("INTEGER");

                b.Property<string>("UserName")
                    .HasMaxLength(256)
                    .HasColumnType("TEXT");

                b.HasKey("Id");

                b.HasIndex("NormalizedEmail")
                    .HasDatabaseName("EmailIndex");

                b.HasIndex("NormalizedUserName")
                    .IsUnique()
                    .HasDatabaseName("UserNameIndex");

                b.ToTable("AspNetUsers");
            });

        modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserClaim<string>", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("INTEGER");

                b.Property<string>("ClaimType")
                    .HasColumnType("TEXT");

                b.Property<string>("ClaimValue")
                    .HasColumnType("TEXT");

                b.Property<string>("UserId")
                    .IsRequired()
                    .HasColumnType("TEXT");

                b.HasKey("Id");

                b.HasIndex("UserId");

                b.ToTable("AspNetUserClaims");
            });

        modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserLogin<string>", b =>
            {
                b.Property<string>("LoginProvider")
                    .HasColumnType("TEXT");

                b.Property<string>("ProviderKey")
                    .HasColumnType("TEXT");

                b.Property<string>("ProviderDisplayName")
                    .HasColumnType("TEXT");

                b.Property<string>("UserId")
                    .IsRequired()
                    .HasColumnType("TEXT");

                b.HasKey("LoginProvider", "ProviderKey");

                b.HasIndex("UserId");

                b.ToTable("AspNetUserLogins");
            });

        modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserToken<string>", b =>
            {
                b.Property<string>("UserId")
                    .HasColumnType("TEXT");

                b.Property<string>("LoginProvider")
                    .HasColumnType("TEXT");

                b.Property<string>("Name")
                    .HasColumnType("TEXT");

                b.Property<string>("Value")
                    .HasColumnType("TEXT");

                b.HasKey("UserId", "LoginProvider", "Name");

                b.ToTable("AspNetUserTokens");
            });

        modelBuilder.Entity("Portfolio.Core.Entities.ContactMessage", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("INTEGER");

                b.Property<string>("Body")
                    .IsRequired()
                    .HasColumnType("TEXT");

                b.Property<string>("Email")
                    .IsRequired()
                    .HasColumnType("TEXT");

                b.Property<bool>("IsArchived")
                    .HasColumnType("INTEGER");

                b.Property<string>("Name")
                    .IsRequired()
                    .HasColumnType("TEXT");

                b.Property<DateTime?>("NotifiedUtc")
                    .HasColumnType("TEXT");

                b.Property<DateTime?>("ReadUtc")
                    .HasColumnType("TEXT");

                b.Property<DateTime>("ReceivedUtc")
                    .HasColumnType("TEXT");

                b.HasKey("Id");

                b.HasIndex("IsArchived", "ReceivedUtc");

                b.ToTable("Messages");
            });

        modelBuilder.Entity("Portfolio.Core.Entities.DailyView", b =>
            {
                b.Property<DateOnly>("Day")
                    .HasColumnType("TEXT");

                b.Property<string>("Path")
                    .HasColumnType("TEXT");

                b.Property<int>("Count")
                    .HasColumnType("INTEGER");

                b.HasKey("Day", "Path");

                b.ToTable("DailyViews");
            });

        modelBuilder.Entity("Portfolio.Core.Entities.Project", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("INTEGER");

                b.Property<string>("Accent")
                    .IsRequired()
                    .HasMaxLength(7)
                    .HasColumnType("TEXT");

                b.Property<string>("CodeNote")
                    .HasColumnType("TEXT");

                b.Property<bool>("IsPublished")
                    .HasColumnType("INTEGER");

                b.Property<string>("LiveUrl")
                    .HasColumnType("TEXT");

                b.Property<string>("Name")
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnType("TEXT");

                b.Property<string>("Period")
                    .IsRequired()
                    .HasColumnType("TEXT");

                b.Property<string>("RepoUrl")
                    .HasColumnType("TEXT");

                b.Property<string>("Size")
                    .IsRequired()
                    .HasColumnType("TEXT");

                b.Property<string>("Slug")
                    .IsRequired()
                    .HasMaxLength(80)
                    .HasColumnType("TEXT");

                b.Property<int>("SortOrder")
                    .HasColumnType("INTEGER");

                b.Property<string>("Summary")
                    .IsRequired()
                    .HasColumnType("TEXT");

                b.Property<string>("Tagline")
                    .IsRequired()
                    .HasColumnType("TEXT");

                b.PrimitiveCollection<string>("Technologies")
                    .IsRequired()
                    .HasColumnType("TEXT");

                b.Property<DateTime>("UpdatedUtc")
                    .HasColumnType("TEXT");

                b.Property<Guid>("Version")
                    .IsConcurrencyToken()
                    .HasColumnType("TEXT");

                b.ComplexCollection(typeof(List<Dictionary<string, object>>), "Highlights", "Portfolio.Core.Entities.Project.Highlights#Highlight", b1 =>
                    {
                        b1.Property<string>("Text")
                            .IsRequired();

                        b1.Property<string>("Title")
                            .IsRequired();

                        b1
                            .ToJson("Highlights")
                            .HasColumnType("TEXT");
                    });

                b.ComplexCollection(typeof(List<Dictionary<string, object>>), "Layers", "Portfolio.Core.Entities.Project.Layers#Layer", b1 =>
                    {
                        b1.Property<string>("Name")
                            .IsRequired();

                        b1.Property<string>("Role")
                            .IsRequired();

                        b1
                            .ToJson("Layers")
                            .HasColumnType("TEXT");
                    });

                b.HasKey("Id");

                b.HasIndex("Slug")
                    .IsUnique();

                b.ToTable("Projects");
            });

        modelBuilder.Entity("Portfolio.Core.Entities.ProjectImage", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("INTEGER");

                b.Property<string>("AltText")
                    .IsRequired()
                    .HasColumnType("TEXT");

                b.Property<string>("FileName")
                    .IsRequired()
                    .HasColumnType("TEXT");

                b.Property<int>("Height")
                    .HasColumnType("INTEGER");

                b.Property<int>("ProjectId")
                    .HasColumnType("INTEGER");

                b.Property<int>("SortOrder")
                    .HasColumnType("INTEGER");

                b.Property<int>("Width")
                    .HasColumnType("INTEGER");

                b.HasKey("Id");

                b.HasIndex("ProjectId");

                b.ToTable("ProjectImages");
            });

        modelBuilder.Entity("Portfolio.Core.Entities.SiteProfile", b =>
            {
                b.Property<int>("Id")
                    .HasColumnType("INTEGER");

                b.Property<string>("Availability")
                    .IsRequired()
                    .HasColumnType("TEXT");

                b.Property<string>("ContactHeading")
                    .IsRequired()
                    .HasColumnType("TEXT");

                b.Property<string>("ContactText")
                    .IsRequired()
                    .HasColumnType("TEXT");

                b.Property<string>("CvFileName")
                    .HasColumnType("TEXT");

                b.Property<string>("FullName")
                    .IsRequired()
                    .HasColumnType("TEXT");

                b.Property<string>("GitHubUrl")
                    .HasColumnType("TEXT");

                b.Property<string>("Headline")
                    .IsRequired()
                    .HasColumnType("TEXT");

                b.Property<string>("Intro")
                    .IsRequired()
                    .HasColumnType("TEXT");

                b.Property<string>("LinkedInUrl")
                    .HasColumnType("TEXT");

                b.Property<string>("PublicEmail")
                    .HasColumnType("TEXT");

                b.Property<Guid>("Version")
                    .IsConcurrencyToken()
                    .HasColumnType("TEXT");

                b.ComplexCollection(typeof(List<Dictionary<string, object>>), "Education", "Portfolio.Core.Entities.SiteProfile.Education#EducationItem", b1 =>
                    {
                        b1.Property<string>("Details")
                            .IsRequired();

                        b1.Property<string>("Title")
                            .IsRequired();

                        b1
                            .ToJson("Education")
                            .HasColumnType("TEXT");
                    });

                b.ComplexCollection(typeof(List<Dictionary<string, object>>), "Languages", "Portfolio.Core.Entities.SiteProfile.Languages#LanguageItem", b1 =>
                    {
                        b1.Property<string>("Details");

                        b1.Property<string>("Level")
                            .IsRequired();

                        b1.Property<string>("Name")
                            .IsRequired();

                        b1
                            .ToJson("Languages")
                            .HasColumnType("TEXT");
                    });

                b.ComplexCollection(typeof(List<Dictionary<string, object>>), "Principles", "Portfolio.Core.Entities.SiteProfile.Principles#Principle", b1 =>
                    {
                        b1.Property<string>("Text")
                            .IsRequired();

                        b1.Property<string>("Title")
                            .IsRequired();

                        b1
                            .ToJson("Principles")
                            .HasColumnType("TEXT");
                    });

                b.ComplexCollection(typeof(List<Dictionary<string, object>>), "Skills", "Portfolio.Core.Entities.SiteProfile.Skills#SkillGroup", b1 =>
                    {
                        b1.Property<string>("Items")
                            .IsRequired();

                        b1.Property<string>("Name")
                            .IsRequired();

                        b1
                            .ToJson("Skills")
                            .HasColumnType("TEXT");
                    });

                b.ComplexCollection(typeof(List<Dictionary<string, object>>), "WorkLog", "Portfolio.Core.Entities.SiteProfile.WorkLog#LogEntry", b1 =>
                    {
                        b1.Property<DateOnly>("Date");

                        b1.Property<string>("Text")
                            .IsRequired();

                        b1
                            .ToJson("WorkLog")
                            .HasColumnType("TEXT");
                    });

                b.HasKey("Id");

                b.ToTable("Profiles", t =>
                    {
                        t.HasCheckConstraint("CK_Profiles_SingleRow", "\"Id\" = 1");
                    });
            });

        modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserClaim<string>", b =>
            {
                b.HasOne("Microsoft.AspNetCore.Identity.IdentityUser", null)
                    .WithMany()
                    .HasForeignKey("UserId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();
            });

        modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserLogin<string>", b =>
            {
                b.HasOne("Microsoft.AspNetCore.Identity.IdentityUser", null)
                    .WithMany()
                    .HasForeignKey("UserId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();
            });

        modelBuilder.Entity("Microsoft.AspNetCore.Identity.IdentityUserToken<string>", b =>
            {
                b.HasOne("Microsoft.AspNetCore.Identity.IdentityUser", null)
                    .WithMany()
                    .HasForeignKey("UserId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();
            });

        modelBuilder.Entity("Portfolio.Core.Entities.ProjectImage", b =>
            {
                b.HasOne("Portfolio.Core.Entities.Project", null)
                    .WithMany("Images")
                    .HasForeignKey("ProjectId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();
            });

        modelBuilder.Entity("Portfolio.Core.Entities.Project", b =>
            {
                b.Navigation("Images");
            });
#pragma warning restore 612, 618
    }
}
