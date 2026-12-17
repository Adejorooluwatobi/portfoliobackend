using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Portfolio.Application.Common.Interfaces;
using Portfolio.Domain.Entities;

namespace Portfolio.Infrastructure.Data.Seed;

public class DataSeeder
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ILogger<DataSeeder> _logger;

    public DataSeeder(AppDbContext context, IPasswordHasher passwordHasher, ILogger<DataSeeder> logger)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        try
        {
            await SeedAdminUserAsync();
            await SeedSiteSettingsAsync();
            await SeedProfileAsync();
            await SeedSocialLinksAsync();
            await SeedHeroSectionAsync();
            await SeedPhilosophyCardsAsync();
            await SeedDisciplineCardsAsync();
            await SeedWorkExperiencesAsync();
            await SeedEducationsAsync();
            await SeedSkillsAsync();
            await SeedProjectsAsync();
            await SeedArticlesAsync();
            await SeedPageSettingsAsync();
            await SeedNavItemsAsync();

            await _context.SaveChangesAsync();
            _logger.LogInformation("Database seeded successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding the database.");
            throw;
        }
    }

    private async Task SeedAdminUserAsync()
    {
        var adminEmail = Environment.GetEnvironmentVariable("ADMIN_EMAIL") ?? "Adejorotgold1@yahoo.com";
        var adminPassword = Environment.GetEnvironmentVariable("ADMIN_PASSWORD") ?? "AdminPassword123!";
        var adminFullName = Environment.GetEnvironmentVariable("ADMIN_FULLNAME") ?? "Oluwatobi Adejoro";

        var existingAdmin = await _context.AdminUsers.FirstOrDefaultAsync(u => u.Email.ToLower() == adminEmail.ToLower());
        if (existingAdmin != null)
        {
            // Sync password hash with .env to ensure admin is never locked out
            existingAdmin.PasswordHash = _passwordHasher.HashPassword(adminPassword);
            existingAdmin.FullName = adminFullName;
            _context.AdminUsers.Update(existingAdmin);
            return;
        }

        var anyAdmin = await _context.AdminUsers.AnyAsync();
        if (anyAdmin) return;

        var admin = new AdminUser
        {
            Email = adminEmail,
            FullName = adminFullName,
            PasswordHash = _passwordHasher.HashPassword(adminPassword),
            Role = "Admin"
        };

        await _context.AdminUsers.AddAsync(admin);
    }

    private async Task SeedSiteSettingsAsync()
    {
        if (await _context.SiteSettings.AnyAsync()) return;

        var settings = new SiteSettings
        {
            SiteTitle = "Oluwatobi Adejoro — Senior Software Engineer",
            Monogram = "OA",
            FaviconUrl = "assets/img/favicon2.jpg",
            DefaultTheme = "dark",
            CopyrightText = "© 2026 Oluwatobi Adejoro. All rights reserved.",
            FooterTagline = "Full-Stack, Distributed Systems & Applied AI — Engineered for scale & resilience.",
            MetaDescription = "Portfolio of Oluwatobi Adejoro, Senior Software Engineer specializing in end-to-end system architecture, high-throughput backend services, and AI-enabled web applications across C# (.NET 8/10, ASP.NET Core), Node.js (NestJS, Express), Python (FastAPI), Angular, and React.",
            FormspreeEndpoint = "https://formspree.io/f/xoqrgaab"
        };

        await _context.SiteSettings.AddAsync(settings);
    }

    private async Task SeedProfileAsync()
    {
        if (await _context.Profiles.AnyAsync()) return;

        var profile = new Profile
        {
            FullName = "Oluwatobi Adejoro",
            PrimaryTitle = "Senior Software Engineer",
            SidebarTitle = "Senior Software Engineer",
            AvatarImageUrl = "assets/img/parsonal-info/oluwatobi-img.jpg",
            AvatarAltText = "Oluwatobi Adejoro - Senior Software Engineer",
            Email = "adejorotgold1@yahoo.com",
            Phone = "+2347080506879",
            PhoneDisplay = "+234 708 050 6879",
            WhatsappUrl = "https://wa.me/2347080506879",
            Location = "Lagos, Nigeria",
            LocationDisplay = "Lagos, Nigeria (Global Remote)",
            Birthday = new DateTime(1999, 6, 24, 0, 0, 0, DateTimeKind.Utc),
            CvFileUrl = Environment.GetEnvironmentVariable("INITIAL_CV_URL") ?? string.Empty,
            CvDownloadName = "OLUWATOBI_Adejoro_CV.pdf",
            IsAvailable = true,
            AvailabilityText = "Available for opportunities",
            EmploymentStatus = "Open to Offers",
            ResponseTime = "< 24 Hours",
            EngagementScope = "Full-time, Contract, Technical Advisory",
            ResponseGuarantee = "Guaranteed reply within 24 hours",
            YearsExperience = 7,
            YearsExperienceSuffix = "7+",
            YearsExperienceLabel = "Production Systems",
            ProjectsCompleted = 10,
            ProjectsCompletedSuffix = "10+",
            ProjectsLabel = "SaaS, AI & Enterprise"
        };

        await _context.Profiles.AddAsync(profile);
    }

    private async Task SeedSocialLinksAsync()
    {
        if (await _context.SocialLinks.AnyAsync()) return;

        var socials = new List<SocialLink>
        {
            new() { Platform = "github", Title = "GitHub", Url = "https://github.com/Adejorooluwatobi", Icon = "terminal", ShowInHeader = true, ShowInFooter = true, ShowInSidebar = false, SortOrder = 1 },
            new() { Platform = "linkedin", Title = "LinkedIn", Url = "https://www.linkedin.com/in/adejoro-oluwatobi-6009411b5/", Icon = "share", ShowInHeader = true, ShowInFooter = true, ShowInSidebar = true, SortOrder = 2 },
            new() { Platform = "twitter", Title = "Twitter / X", Url = "https://x.com/tgold_adejoro", Icon = "chat", ShowInHeader = false, ShowInFooter = true, ShowInSidebar = true, SortOrder = 3 },
            new() { Platform = "facebook", Title = "Facebook", Url = "https://web.facebook.com/oluwatobi.adejoro.2025", Icon = "facebook", ShowInHeader = false, ShowInFooter = false, ShowInSidebar = true, SortOrder = 4 },
            new() { Platform = "instagram", Title = "Instagram", Url = "https://www.instagram.com/oluwa_tgold/", Icon = "instagram", ShowInHeader = false, ShowInFooter = false, ShowInSidebar = true, SortOrder = 5 }
        };

        await _context.SocialLinks.AddRangeAsync(socials);
    }

    private async Task SeedHeroSectionAsync()
    {
        if (await _context.HeroSections.AnyAsync()) return;

        var hero = new HeroSection
        {
            CategoryBadgeText = "Full-Stack • Distributed Systems • Applied AI",
            CategoryBadgeIcon = "code_blocks",
            Headline = "Architecting High-Throughput Systems & AI-Enabled Web Platforms",
            BioLead = "Senior Software Engineer specializing in end-to-end system architecture, high-throughput backend services, and AI-enabled web applications across C# (.NET 8/10, ASP.NET Core), Node.js (NestJS, Express), and Python (FastAPI).",
            BioFrontend = "Proven track record leading engineering teams and shipping multi-tenant SaaS, legal-tech, fintech, and e-commerce platforms from architectural design to cloud production—paired with responsive Angular, React, and Next.js frontends.",
            BioBackend = "Combines Clean Architecture & DDD, asynchronous messaging (RabbitMQ), distributed caching (Redis), and enterprise security (Keycloak IAM, Cloudflare WAF) with applied AI workflows (RAG, LLM orchestration, OCR pipelines) on Azure, GCP, and AWS.",
            PrimaryCtaText = "Explore Featured Works",
            PrimaryCtaUrl = "portfolio",
            PrimaryCtaIcon = "layers",
            SecondaryCtaText = "Inspect Tech Stack",
            SecondaryCtaUrl = "resume",
            SecondaryCtaIcon = "terminal",
            TertiaryCtaText = "Track Record",
            TertiaryCtaUrl = "resume#experience",
            TertiaryCtaIcon = "history_edu"
        };

        await _context.HeroSections.AddAsync(hero);
    }

    private async Task SeedPhilosophyCardsAsync()
    {
        if (await _context.PhilosophyCards.AnyAsync()) return;

        var cards = new List<PhilosophyCard>
        {
            new() { Icon = "speed", Title = "High-Throughput & Caching", Description = "15–85ms median execution, Redis caching, rate-limiting, RabbitMQ workers & k6 load-tested resilience.", SortOrder = 1, AccentColor = "#8b5cf6" },
            new() { Icon = "security", Title = "Enterprise Security & DDD", Description = "Clean Architecture, Domain-Driven Design, Keycloak SSO/IAM, Cloudflare WAF & multi-tenant RBAC.", SortOrder = 2, AccentColor = "#10b981" },
            new() { Icon = "auto_awesome", Title = "Applied AI & Modern UI", Description = "Production RAG search, LLM orchestration, OCR pipelines paired with responsive Angular & React clients.", SortOrder = 3, AccentColor = "#0ea5e9" }
        };

        await _context.PhilosophyCards.AddRangeAsync(cards);
    }

    private async Task SeedDisciplineCardsAsync()
    {
        if (await _context.DisciplineCards.AnyAsync()) return;

        var c1 = new DisciplineCard
        {
            IndexTag = "01 // BACKEND",
            Icon = "dns",
            Title = "Backend & Distributed Systems",
            Description = "Architecting high-throughput APIs and event-driven microservices in ASP.NET Core (.NET 8/10), NestJS, Express, and Python (FastAPI) with Clean Architecture, DDD, Redis caching, and RabbitMQ queues.",
            AccentColor = "#8b5cf6",
            SortOrder = 1,
            Tags = new List<DisciplineCardTag>
            {
                new() { TagName = "ASP.NET Core", SortOrder = 1 },
                new() { TagName = "NestJS", SortOrder = 2 },
                new() { TagName = "FastAPI", SortOrder = 3 },
                new() { TagName = "RabbitMQ", SortOrder = 4 }
            }
        };

        var c2 = new DisciplineCard
        {
            IndexTag = "02 // APPLIED AI",
            Icon = "psychology",
            Title = "Applied AI & Document Tech",
            Description = "Engineering production Retrieval-Augmented Generation (RAG) search, resilient LLM API orchestration with retry/rate-limit handling, and asynchronous OCR & document processing pipelines.",
            AccentColor = "#10b981",
            SortOrder = 2,
            Tags = new List<DisciplineCardTag>
            {
                new() { TagName = "RAG Search", SortOrder = 1 },
                new() { TagName = "LLM APIs", SortOrder = 2 },
                new() { TagName = "OCR / Tesseract", SortOrder = 3 },
                new() { TagName = "LibreOffice", SortOrder = 4 }
            }
        };

        var c3 = new DisciplineCard
        {
            IndexTag = "03 // FRONTEND",
            Icon = "widgets",
            Title = "Full-Stack & Frontend UI",
            Description = "Shipping multi-tenant SaaS portals, real-time WebSocket chat and scheduling workflows, and responsive, accessible interfaces built with Angular, React, Next.js, and Tailwind CSS.",
            AccentColor = "#0ea5e9",
            SortOrder = 3,
            Tags = new List<DisciplineCardTag>
            {
                new() { TagName = "Angular", SortOrder = 1 },
                new() { TagName = "React / Next.js", SortOrder = 2 },
                new() { TagName = "Tailwind CSS", SortOrder = 3 },
                new() { TagName = "TypeScript", SortOrder = 4 }
            }
        };

        var c4 = new DisciplineCard
        {
            IndexTag = "04 // CLOUD & SEC",
            Icon = "cloud_done",
            Title = "Cloud, DevOps & Security",
            Description = "Deploying Docker & Kubernetes workloads across Azure, GCP, and AWS—hardened with Keycloak IAM, Cloudflare WAF, automated CI/CD, and k6/xUnit/Jest test suites.",
            AccentColor = "#f59e0b",
            SortOrder = 4,
            Tags = new List<DisciplineCardTag>
            {
                new() { TagName = "Azure / GCP", SortOrder = 1 },
                new() { TagName = "Docker & K8s", SortOrder = 2 },
                new() { TagName = "Keycloak IAM", SortOrder = 3 },
                new() { TagName = "Cloudflare WAF", SortOrder = 4 }
            }
        };

        await _context.DisciplineCards.AddRangeAsync(c1, c2, c3, c4);
    }

    private async Task SeedWorkExperiencesAsync()
    {
        if (await _context.WorkExperiences.AnyAsync()) return;

        var e1 = new WorkExperience
        {
            JobTitle = "Senior Backend & Full-Stack Engineer",
            CompanyName = "TOMA Legal (TOMA Tech Ltd)",
            EmploymentType = "Legal-Tech",
            DateRange = "June 2026 — Present",
            IsCurrent = true,
            Description = "• **PHiL Document Platform Architecture:** Owned the end-to-end backend architecture and full-stack delivery of PHiL, a production legal document processing, automated template drafting, and OCR extraction platform managing 1,500+ legal documents, templates, and precedents.\n• **API Performance, Caching & Resilience:** Engineered ASP.NET Core (.NET 10) APIs with Redis caching and per-user rate-limiting (600 req/min authenticated), achieving 15–85ms median server/database execution times and sustaining 80–90 req/sec burst traffic with zero 5xx errors in k6 load benchmarks.\n• **Enterprise Security & Asynchronous Workers:** Secured multi-tenant access with Keycloak IAM and Cloudflare WAF/DNS policies while offloading heavy PDF/DOCX conversions and OCR extraction to asynchronous RabbitMQ worker pipelines.\n• **Legal Retrieve & Certify Enhancements:** Delivered production bug fixes, feature updates, and maintenance across Legal Retrieve (statutory and precedent RAG search) and Certify (study track and credential workflows), integrating Frappe ERP and Strapi CMS with React and Angular clients.",
            AccentVariant = "primary",
            SortOrder = 1,
            Technologies = new List<ExperienceTechnology>
            {
                new() { Name = "ASP.NET Core (.NET 10)", SortOrder = 1 },
                new() { Name = "Redis", SortOrder = 2 },
                new() { Name = "RabbitMQ", SortOrder = 3 },
                new() { Name = "Keycloak IAM", SortOrder = 4 },
                new() { Name = "Cloudflare WAF", SortOrder = 5 },
                new() { Name = "k6", SortOrder = 6 },
                new() { Name = "RAG & OCR", SortOrder = 7 },
                new() { Name = "React & Angular", SortOrder = 8 }
            }
        };

        var e2 = new WorkExperience
        {
            JobTitle = "Backend Lead Engineer",
            CompanyName = "Afridam AI",
            EmploymentType = "AI SaaS Platform",
            DateRange = "October 2025 — April 2026",
            IsCurrent = false,
            Description = "• **Technical Leadership & Team Enablement:** Led a team of software engineers across backend and frontend delivery—establishing code review standards, guiding junior developers through frontend/API integration bottlenecks, and owning core system architecture.\n• **Greenfield SaaS Architecture:** Architected and built the core backend from scratch using NestJS, TypeScript, Prisma, and PostgreSQL under Domain-Driven Design (DDD) and clean architecture principles.\n• **Resilient AI & Real-Time Pipelines:** Engineered fault-tolerant external AI integration services with rate-limit handling and retry resilience, alongside real-time WebSocket chat, event-driven notifications, and live specialist appointment scheduling.\n• **Commerce, Payments & Cloud Deployment:** Built multi-role access control (Admin, Specialists, Vendors), an embedded e-commerce module, and payment gateway workflows with transaction validation and error recovery on Google Cloud Platform.",
            AccentVariant = "secondary",
            SortOrder = 2,
            Technologies = new List<ExperienceTechnology>
            {
                new() { Name = "NestJS", SortOrder = 1 },
                new() { Name = "TypeScript", SortOrder = 2 },
                new() { Name = "Prisma", SortOrder = 3 },
                new() { Name = "PostgreSQL", SortOrder = 4 },
                new() { Name = "DDD", SortOrder = 5 },
                new() { Name = "WebSockets", SortOrder = 6 },
                new() { Name = "AI Integration", SortOrder = 7 },
                new() { Name = "Google Cloud", SortOrder = 8 }
            }
        };

        var e3 = new WorkExperience
        {
            JobTitle = "Senior Full-Stack Software Engineer",
            CompanyName = "Cytech Consult",
            EmploymentType = "IT Consulting",
            DateRange = "March 2020 — Present",
            IsCurrent = true,
            Description = "Full-time contract engineer (2020–2025); non-exclusive consulting engagement (2025–Present)\n• **NNSS Smart School System (Backend Architecture & Full-Stack):** Architected the high-concurrency Python (FastAPI) backend and contributed across Angular portals for a campus digital wallet serving parents, students, and administrators—implementing audit-logged ledger transactions, role-based access control, and real-time spending analytics.\n• **Grace n Grit (E-Commerce & 3PL Logistics):** Stepped in during the final pre-launch sprint to resolve integration bottlenecks, harden RabbitMQ order queues and Redis caching, and finalize ASP.NET Core/Angular workflows on Azure—passing 100+ concurrent user load tests on schedule.\n• **Enterprise API & Cloud Delivery:** Built modular microservices and REST/GraphQL APIs backed by PostgreSQL, SQL Server, and MongoDB—eliminating N+1 query bottlenecks, containerizing services with Docker/Kubernetes, and automating CI/CD pipelines secured behind Cloudflare.\n• **Early Engineering Foundation (Netop Placement):** Completed an engineering internship placement at Netop Business Systems (Aug 2018 – Jan 2019) via Cytech Consult, building frontend web components in HTML, CSS, and JavaScript and adopting structured Git code review and QA practices.",
            AccentVariant = "neutral",
            SortOrder = 3,
            Technologies = new List<ExperienceTechnology>
            {
                new() { Name = "Python (FastAPI)", SortOrder = 1 },
                new() { Name = "ASP.NET Core", SortOrder = 2 },
                new() { Name = "Angular", SortOrder = 3 },
                new() { Name = "RabbitMQ", SortOrder = 4 },
                new() { Name = "Redis", SortOrder = 5 },
                new() { Name = "Azure", SortOrder = 6 },
                new() { Name = "PostgreSQL / SQL Server", SortOrder = 7 },
                new() { Name = "Docker & K8s", SortOrder = 8 }
            }
        };

        await _context.WorkExperiences.AddRangeAsync(e1, e2, e3);
    }

    private async Task SeedEducationsAsync()
    {
        if (await _context.Educations.AnyAsync()) return;

        var edus = new List<Education>
        {
            new()
            {
                DegreeTitle = "B.Sc. in Computer Science",
                InstitutionName = "National Open University of Nigeria",
                Location = "Lagos, Nigeria",
                DateRange = "Graduated: September 2021",
                Icon = "school",
                Description = "Core foundation in software engineering, algorithms, database architecture, distributed systems, and computer networks.",
                CredentialType = "Degree",
                SortOrder = 1
            }
        };

        await _context.Educations.AddRangeAsync(edus);
    }

    private async Task SeedSkillsAsync()
    {
        if (await _context.SkillCategories.AnyAsync()) return;

        var catBackend = new SkillCategory
        {
            Title = "Backend & APIs",
            Subtitle = "High-throughput services & ORMs",
            Icon = "dns",
            AccentColorToken = "primary",
            SortOrder = 1,
            Skills = new List<SkillItem>
            {
                new() { Name = "ASP.NET Core (.NET 8/10)", ProficiencyPercent = 95, IsPrimary = true, SortOrder = 1 },
                new() { Name = "Node.js (NestJS & Express)", ProficiencyPercent = 94, IsPrimary = true, SortOrder = 2 },
                new() { Name = "Python (FastAPI)", ProficiencyPercent = 88, IsPrimary = true, SortOrder = 3 },
                new() { Name = "REST, GraphQL, gRPC & WebSockets", ProficiencyPercent = 93, IsPrimary = true, SortOrder = 4 },
                new() { Name = "EF Core", IsPrimary = false, SortOrder = 5 },
                new() { Name = "Dapper", IsPrimary = false, SortOrder = 6 },
                new() { Name = "Prisma", IsPrimary = false, SortOrder = 7 }
            }
        };

        var catFrontend = new SkillCategory
        {
            Title = "Languages & Frontend",
            Subtitle = "Core languages & modern UI",
            Icon = "web",
            AccentColorToken = "secondary",
            SortOrder = 2,
            Skills = new List<SkillItem>
            {
                new() { Name = "C# & TypeScript / JS (ES6+)", ProficiencyPercent = 95, IsPrimary = true, SortOrder = 1 },
                new() { Name = "Angular Framework", ProficiencyPercent = 92, IsPrimary = true, SortOrder = 2 },
                new() { Name = "React & Next.js", ProficiencyPercent = 94, IsPrimary = true, SortOrder = 3 },
                new() { Name = "Python & SQL", ProficiencyPercent = 90, IsPrimary = true, SortOrder = 4 },
                new() { Name = "Tailwind CSS", IsPrimary = false, SortOrder = 5 },
                new() { Name = "HTML5 / CSS3", IsPrimary = false, SortOrder = 6 },
                new() { Name = "Redux", IsPrimary = false, SortOrder = 7 },
                new() { Name = "Context API", IsPrimary = false, SortOrder = 8 }
            }
        };

        var catData = new SkillCategory
        {
            Title = "Data, Search & Messaging",
            Subtitle = "Databases, caching & queues",
            Icon = "database",
            AccentColorToken = "tertiary",
            SortOrder = 3,
            Skills = new List<SkillItem>
            {
                new() { Name = "PostgreSQL & SQL Server", ProficiencyPercent = 93, IsPrimary = true, SortOrder = 1 },
                new() { Name = "Redis Caching & Rate-Limiting", ProficiencyPercent = 91, IsPrimary = true, SortOrder = 2 },
                new() { Name = "RabbitMQ Async Workers", ProficiencyPercent = 90, IsPrimary = true, SortOrder = 3 },
                new() { Name = "MongoDB, MySQL & OpenSearch", ProficiencyPercent = 87, IsPrimary = true, SortOrder = 4 },
                new() { Name = "OpenSearch", IsPrimary = false, SortOrder = 5 },
                new() { Name = "MySQL", IsPrimary = false, SortOrder = 6 },
                new() { Name = "MongoDB", IsPrimary = false, SortOrder = 7 }
            }
        };

        var catCloud = new SkillCategory
        {
            Title = "Cloud, DevOps & Security",
            Subtitle = "Multi-cloud, IAM & pipelines",
            Icon = "cloud_sync",
            AccentColorToken = "primary",
            SortOrder = 4,
            Skills = new List<SkillItem>
            {
                new() { Name = "Azure, GCP & AWS", ProficiencyPercent = 90, IsPrimary = true, SortOrder = 1 },
                new() { Name = "Docker & Kubernetes", ProficiencyPercent = 88, IsPrimary = true, SortOrder = 2 },
                new() { Name = "Keycloak (SSO/IAM) & Cloudflare", ProficiencyPercent = 89, IsPrimary = true, SortOrder = 3 },
                new() { Name = "Azure App Services / SQL", IsPrimary = false, SortOrder = 4 },
                new() { Name = "GitLab CI/CD", IsPrimary = false, SortOrder = 5 },
                new() { Name = "GitHub Actions", IsPrimary = false, SortOrder = 6 },
                new() { Name = "Cloudflare WAF/DNS/SSL", IsPrimary = false, SortOrder = 7 }
            }
        };

        var catAi = new SkillCategory
        {
            Title = "Applied AI & Document Tech",
            Subtitle = "RAG, LLMs & OCR pipelines",
            Icon = "psychology",
            AccentColorToken = "secondary",
            SortOrder = 5,
            Skills = new List<SkillItem>
            {
                new() { Name = "Retrieval-Augmented Generation (RAG)", ProficiencyPercent = 88, IsPrimary = true, SortOrder = 1 },
                new() { Name = "LLM API Orchestration", ProficiencyPercent = 90, IsPrimary = true, SortOrder = 2 },
                new() { Name = "OCR & Document Pipelines", ProficiencyPercent = 91, IsPrimary = true, SortOrder = 3 },
                new() { Name = "LibreOffice", IsPrimary = false, SortOrder = 4 },
                new() { Name = "Tesseract OCR", IsPrimary = false, SortOrder = 5 },
                new() { Name = "Azure Cognitive Services", IsPrimary = false, SortOrder = 6 }
            }
        };

        var catArch = new SkillCategory
        {
            Title = "Architecture & Testing",
            Subtitle = "System design & verification",
            Icon = "architecture",
            AccentColorToken = "tertiary",
            SortOrder = 6,
            Skills = new List<SkillItem>
            {
                new() { Name = "DDD, Clean Architecture & SOLID", ProficiencyPercent = 94, IsPrimary = true, SortOrder = 1 },
                new() { Name = "Microservices & Event-Driven Design", ProficiencyPercent = 92, IsPrimary = true, SortOrder = 2 },
                new() { Name = "k6 Load Testing & Unit/E2E Suites", ProficiencyPercent = 90, IsPrimary = true, SortOrder = 3 },
                new() { Name = "xUnit / NUnit", IsPrimary = false, SortOrder = 4 },
                new() { Name = "Moq", IsPrimary = false, SortOrder = 5 },
                new() { Name = "Jest", IsPrimary = false, SortOrder = 6 },
                new() { Name = "Cypress", IsPrimary = false, SortOrder = 7 }
            }
        };

        await _context.SkillCategories.AddRangeAsync(catBackend, catFrontend, catData, catCloud, catAi, catArch);
    }

    private async Task SeedProjectsAsync()
    {
        if (await _context.ProjectCategories.AnyAsync()) return;

        var catAll = new ProjectCategory { Slug = "all", Label = "All", SortOrder = 1 };
        var catFullstack = new ProjectCategory { Slug = "fullstack", Label = "Fullstack", SortOrder = 2 };
        var catFrontend = new ProjectCategory { Slug = "frontend", Label = "Frontend", SortOrder = 3 };
        var catAiBackend = new ProjectCategory { Slug = "ai-backend", Label = "AI & Backend", SortOrder = 4 };

        await _context.ProjectCategories.AddRangeAsync(catAll, catFullstack, catFrontend, catAiBackend);

        var p1 = new Project
        {
            Slug = "tslhub",
            Title = "TSL Hub Law Firm Platform",
            ClientName = "TSL Legal Practitioners",
            CategoryBadgeText = "Legal Tech • Fullstack",
            Timeframe = "2023 — 2024",
            ShortDescription = "Corporate legal practice digital ecosystem engineered for TSL Hub. Delivers responsive practice area directories, client consultation inquiry workflows, accessible typography, and SEO-optimized web performance.",
            ImageUrl = "assets/img/work/logo (1).png",
            ImageAlt = "TSL Hub Law Firm Platform Logo",
            LiveUrl = "https://tslhub.org/index.html",
            HasCaseStudy = true,
            IsPublished = true,
            SortOrder = 1,
            Tags = new List<ProjectTag>
            {
                new() { TagName = "HTML5 / Semantic", SortOrder = 1 },
                new() { TagName = "CSS3 / SASS", SortOrder = 2 },
                new() { TagName = "JavaScript", SortOrder = 3 },
                new() { TagName = "Responsive UI", SortOrder = 4 },
                new() { TagName = "SEO Tuning", SortOrder = 5 }
            },
            CategoryMaps = new List<ProjectCategoryMap>
            {
                new() { ProjectCategory = catFullstack },
                new() { ProjectCategory = catFrontend }
            },
            CaseStudy = new CaseStudy
            {
                Title = "TSL Hub Law Firm Platform",
                CategoryLabel = "Fullstack / Legal Tech",
                Year = "2023 — 2024",
                ClientName = "TSL Legal Practitioners",
                HeroImageUrl = "assets/img/work/logo (1).png",
                Summary = "Comprehensive corporate web platform and digital service gateway for TSL Hub law firm. Designed with high-performance responsive frontend, accessibility compliance, service directory, and client consultation booking architecture.",
                LiveUrl = "https://tslhub.org/index.html",
                Highlights = new List<CaseStudyHighlight>
                {
                    new() { HighlightText = "Responsive client portal with fluid transitions and legal advisory categories", SortOrder = 1 },
                    new() { HighlightText = "SEO-optimized architecture achieving high Google Lighthouse performance scores", SortOrder = 2 },
                    new() { HighlightText = "Integrated appointment inquiry and corporate communication workflows", SortOrder = 3 },
                    new() { HighlightText = "Cross-browser and mobile device compatibility testing across all resolutions", SortOrder = 4 }
                },
                Technologies = new List<CaseStudyTechnology>
                {
                    new() { Name = "HTML5", SortOrder = 1 },
                    new() { Name = "Modern CSS3", SortOrder = 2 },
                    new() { Name = "JavaScript", SortOrder = 3 },
                    new() { Name = "Responsive UI/UX", SortOrder = 4 },
                    new() { Name = "SEO Optimization", SortOrder = 5 }
                }
            }
        };

        var p2 = new Project
        {
            Slug = "comza",
            Title = "Comza Africa Commercial Ecosystem",
            ClientName = "Comza Africa",
            CategoryBadgeText = "Commercial Ecosystem",
            Timeframe = "2023 — 2024",
            ShortDescription = "Pan-African commercial venture digital ecosystem built to present multi-sector trading, modern logistics, and investment opportunities with high visual authority and responsive customer interaction channels.",
            ImageUrl = "assets/img/work/comza.png",
            ImageAlt = "Comza Africa Platform Logo",
            LiveUrl = "https://www.comzafrica.com/index.html",
            HasCaseStudy = true,
            IsPublished = true,
            SortOrder = 2,
            Tags = new List<ProjectTag>
            {
                new() { TagName = "JavaScript ES6+", SortOrder = 1 },
                new() { TagName = "Modern UI/UX", SortOrder = 2 },
                new() { TagName = "Interactive Catalog", SortOrder = 3 },
                new() { TagName = "Responsive Layout", SortOrder = 4 }
            },
            CategoryMaps = new List<ProjectCategoryMap>
            {
                new() { ProjectCategory = catFullstack },
                new() { ProjectCategory = catFrontend }
            },
            CaseStudy = new CaseStudy
            {
                Title = "Comza Africa Commercial Ecosystem",
                CategoryLabel = "Fullstack Commercial Platform",
                Year = "2023 — 2024",
                ClientName = "Comza Africa",
                HeroImageUrl = "assets/img/work/comza.png",
                Summary = "Pan-African commercial venture digital ecosystem built to present multi-sector trading, modern logistics, and investment opportunities with modern branding, high visual authority, and seamless customer interaction channels.",
                LiveUrl = "https://www.comzafrica.com/index.html",
                Highlights = new List<CaseStudyHighlight>
                {
                    new() { HighlightText = "High-conversion corporate showcase engineered for mobile-first African and global traffic", SortOrder = 1 },
                    new() { HighlightText = "Dynamic product & service discovery layout with optimized media delivery", SortOrder = 2 },
                    new() { HighlightText = "Integrated direct client lead routing with responsive contact validation", SortOrder = 3 },
                    new() { HighlightText = "Sub-second first-contentful paint performance tuning", SortOrder = 4 }
                },
                Technologies = new List<CaseStudyTechnology>
                {
                    new() { Name = "JavaScript ES6+", SortOrder = 1 },
                    new() { Name = "Modern UI/UX", SortOrder = 2 },
                    new() { Name = "CSS Architecture", SortOrder = 3 },
                    new() { Name = "Performance Optimization", SortOrder = 4 }
                }
            }
        };

        var p3 = new Project
        {
            Slug = "aitoolkit",
            Title = "AI Productivity Toolkit (Doyin Chris)",
            ClientName = "Doyin Chris Solutions",
            CategoryBadgeText = "AI & Web Application",
            Timeframe = "2024",
            ShortDescription = "Dark-themed AI productivity suite providing automated prompt engineering tools, content synthesis helpers, and tactile utility widgets designed for high-focus digital workflows.",
            ImageUrl = "assets/img/work/AI-Powerd.jpg",
            ImageAlt = "AI Productivity Toolkit",
            LiveUrl = "https://doyincl.github.io/Ai/",
            HasCaseStudy = true,
            IsPublished = true,
            SortOrder = 3,
            Tags = new List<ProjectTag>
            {
                new() { TagName = "AI Workflows", SortOrder = 1 },
                new() { TagName = "JavaScript", SortOrder = 2 },
                new() { TagName = "Tactile Dark UI", SortOrder = 3 },
                new() { TagName = "Modern CSS", SortOrder = 4 }
            },
            CategoryMaps = new List<ProjectCategoryMap>
            {
                new() { ProjectCategory = catAiBackend },
                new() { ProjectCategory = catFrontend }
            },
            CaseStudy = new CaseStudy
            {
                Title = "AI Productivity Toolkit",
                CategoryLabel = "AI & Fullstack Application",
                Year = "2024",
                ClientName = "Doyin Chris Solutions",
                HeroImageUrl = "assets/img/work/AI-Powerd.jpg",
                Summary = "Modern AI-driven productivity dashboard enabling intelligent content synthesis, workflow acceleration, and automated prompt engineering tools in a dark-themed user interface.",
                LiveUrl = "https://doyincl.github.io/Ai/",
                Highlights = new List<CaseStudyHighlight>
                {
                    new() { HighlightText = "Interactive AI utility widgets engineered with responsive modern styling", SortOrder = 1 },
                    new() { HighlightText = "Client-side state management for prompt generation and output caching", SortOrder = 2 },
                    new() { HighlightText = "Intuitive tactile dark UI with neon glow indicators and instant feedback", SortOrder = 3 },
                    new() { HighlightText = "Extensible component system ready for enterprise LLM endpoint integrations", SortOrder = 4 }
                },
                Technologies = new List<CaseStudyTechnology>
                {
                    new() { Name = "AI Integrations", SortOrder = 1 },
                    new() { Name = "JavaScript", SortOrder = 2 },
                    new() { Name = "Responsive UI", SortOrder = 3 },
                    new() { Name = "Modern CSS", SortOrder = 4 },
                    new() { Name = "API Client", SortOrder = 5 }
                }
            }
        };

        var p4 = new Project
        {
            Slug = "gateway",
            Title = "Distributed Microservices Gateway",
            ClientName = "Oluwatobi Adejoro",
            CategoryBadgeText = "Cloud Architecture",
            Timeframe = "2023 — 2024",
            ShortDescription = "Central reverse proxy and authentication gateway engineered with Node.js and NestJS. Implements token rotation (JWT), rate limiting, payload validation, and sub-50ms caching using Redis and PostgreSQL.",
            IconKey = "dns",
            GithubUrl = "https://github.com",
            ArticleUrl = "articles.html",
            HasCaseStudy = false,
            IsPublished = true,
            SortOrder = 4,
            Tags = new List<ProjectTag>
            {
                new() { TagName = "NestJS", SortOrder = 1 },
                new() { TagName = "Node.js", SortOrder = 2 },
                new() { TagName = "Redis Caching", SortOrder = 3 },
                new() { TagName = "PostgreSQL", SortOrder = 4 },
                new() { TagName = "Docker", SortOrder = 5 }
            },
            CategoryMaps = new List<ProjectCategoryMap>
            {
                new() { ProjectCategory = catAiBackend },
                new() { ProjectCategory = catFullstack }
            }
        };

        await _context.Projects.AddRangeAsync(p1, p2, p3, p4);
    }

    private async Task SeedArticlesAsync()
    {
        if (await _context.Articles.AnyAsync()) return;

        var a1 = new Article
        {
            Slug = "nestjs-ecommerce-endpoints",
            Title = "Creating Scalable E-Commerce Endpoints Using Node.js & NestJS Technology",
            Excerpt = "A comprehensive architectural walkthrough examining how to architect robust, type-safe e-commerce endpoints with NestJS. Covers dependency injection, payload validation pipes, controller-service separation, and database transaction consistency.",
            Category = "Backend & NestJS",
            PublicationType = "Software Development Guide",
            PublishStatus = "Published",
            ReadTimeMinutes = 6,
            ImageUrl = "/uploads/portfolio/articles/blog-img3_1b66dacf005b4d6e9155c9ceeb9d93fa.png",
            ImageAlt = "NestJS E-commerce architecture guide",
            LinkedinUrl = "https://bit.ly/46uFXSL",
            TwitterUrl = "https://x.com/tgold_adejoro/status/1940115330845876375",
            FooterAnnotation = "bit.ly/46uFXSL",
            PublishedAt = new DateTime(2026, 6, 28, 0, 0, 0, DateTimeKind.Utc),
            IsActive = true,
            SortOrder = 1,
            Tags = new List<ArticleTag>
            {
                new() { TagName = "NestJS", SortOrder = 1 },
                new() { TagName = "Node.js", SortOrder = 2 },
                new() { TagName = "TypeScript", SortOrder = 3 },
                new() { TagName = "REST APIs", SortOrder = 4 }
            },
            Links = new List<ArticleLink>
            {
                new() { Title = "LinkedIn", Url = "https://bit.ly/46uFXSL", Icon = "share", SortOrder = 1 },
                new() { Title = "X / Thread", Url = "https://x.com/tgold_adejoro/status/1940115330845876375", Icon = "chat", SortOrder = 2 }
            }
        };

        var a2 = new Article
        {
            Slug = "enterprise-typescript-architecture",
            Title = "Enterprise TypeScript & Modular Architecture Patterns in Production Systems",
            Excerpt = "Key insights on implementing clean interfaces, strict typing boundaries, and modular domain architecture. Explores how domain-driven design principles help engineering teams reduce runtime exceptions and maintain long-term velocity.",
            Category = "Architecture & Patterns",
            PublicationType = "LinkedIn Technical Post",
            PublishStatus = "Published",
            ReadTimeMinutes = 5,
            ImageUrl = "assets/img/blog/blog-img3.png",
            ImageAlt = "TypeScript Architecture Discussion",
            LinkedinUrl = "https://www.linkedin.com/posts/adejoro-oluwatobi-6009411b5_softwaredevelopment-nestjs-typescript-activity-7377137213349707776-I7SF",
            TwitterUrl = "https://x.com/tgold_adejoro/status/1971370634048569808",
            FooterAnnotation = "Published Post",
            PublishedAt = new DateTime(2026, 8, 28, 16, 23, 57, DateTimeKind.Utc),
            IsActive = true,
            SortOrder = 2,
            Tags = new List<ArticleTag>
            {
                new() { TagName = "TypeScript", SortOrder = 1 },
                new() { TagName = "Clean Architecture", SortOrder = 2 },
                new() { TagName = "Design Patterns", SortOrder = 3 },
                new() { TagName = "Best Practices", SortOrder = 4 }
            },
            Links = new List<ArticleLink>
            {
                new() { Title = "LinkedIn", Url = "https://www.linkedin.com/posts/adejoro-oluwatobi-6009411b5_softwaredevelopment-nestjs-typescript-activity-7377137213349707776-I7SF", Icon = "share", SortOrder = 1 },
                new() { Title = "X / Thread", Url = "https://x.com/tgold_adejoro/status/1971370634048569808", Icon = "chat", SortOrder = 2 }
            }
        };

        await _context.Articles.AddRangeAsync(a1, a2);
    }

    private async Task SeedPageSettingsAsync()
    {
        if (await _context.PageSettings.AnyAsync()) return;

        var pages = new List<PageSettings>
        {
            new()
            {
                PageKey = "index",
                SeoTitle = "Oluwatobi Adejoro — Senior Software Engineer",
                SeoDescription = "Portfolio of Oluwatobi Adejoro, Senior Software Engineer specializing in end-to-end system architecture, high-throughput backend services, and AI-enabled web applications across C# (.NET 8/10, ASP.NET Core), Node.js (NestJS, Express), Python (FastAPI), Angular, and React.",
                HeroHeading = "Architecting High-Throughput Systems & AI-Enabled Web Platforms"
            },
            new()
            {
                PageKey = "resume",
                SeoTitle = "Resume & Technical Skills — Oluwatobi Adejoro",
                SeoDescription = "Professional experience, career timeline, formal education, and technical ecosystem of Oluwatobi Adejoro, Senior Software Engineer specializing in Full-Stack, Distributed Systems & Applied AI.",
                HeroBadgeIcon = "history_edu",
                HeroBadgeText = "Professional Track Record",
                HeroHeading = "Experience, Credentials & Skills",
                HeroSubtitle = "Senior Software Engineer leading teams and architecting high-throughput distributed backends, applied AI pipelines, and multi-tenant SaaS platforms across .NET, Node.js, Python, Angular, and React."
            },
            new()
            {
                PageKey = "portfolio",
                SeoTitle = "Featured Works & Projects — Oluwatobi Adejoro",
                SeoDescription = "Production multi-tenant SaaS, legal-tech, fintech, e-commerce, and AI-enabled systems engineered by Oluwatobi Adejoro, Senior Software Engineer.",
                HeroBadgeIcon = "verified",
                HeroBadgeText = "Engineered Implementations",
                HeroHeading = "Featured Real-World Works",
                HeroSubtitle = "Multi-tenant SaaS, legal-tech, fintech, e-commerce, and AI-enabled platforms engineered across .NET, NestJS, FastAPI, Angular, and React."
            },
            new()
            {
                PageKey = "articles",
                SeoTitle = "Technical Articles & Engineering Insights — Oluwatobi Adejoro",
                SeoDescription = "Technical publications on ASP.NET Core (.NET 8/10), NestJS, FastAPI, distributed systems, Clean Architecture, and applied AI by Oluwatobi Adejoro.",
                HeroBadgeIcon = "edit_note",
                HeroBadgeText = "Knowledge Sharing",
                HeroHeading = "Technical Writing & Architecture",
                HeroSubtitle = "In-depth engineering write-ups covering ASP.NET Core (.NET 8/10), NestJS, FastAPI, distributed caching, Clean Architecture/DDD, and applied AI workflows.",
                CalloutHeadline = "Have a technical project or inquiry in mind?",
                CalloutBody = "Available for Senior Software Engineering roles, distributed systems architecture, and applied AI consulting.",
                CalloutButtonText = "Let's Talk",
                CalloutButtonHref = "contact"
            },
            new()
            {
                PageKey = "contact",
                SeoTitle = "Contact & Inquiries — Oluwatobi Adejoro",
                SeoDescription = "Get in touch with Oluwatobi Adejoro, Senior Software Engineer specializing in Full-Stack, Distributed Systems & Applied AI. Inquire about senior roles, contracts, or architecture advisory.",
                HeroBadgeText = "Available for work",
                HeroHeading = "Let's Engineer Something Remarkable",
                HeroSubtitle = "Whether you are hiring a Senior Software Engineer for a full-time global remote role, architecting high-throughput distributed backends, or building applied AI & multi-tenant SaaS platforms, my inbox is open."
            }
        };

        await _context.PageSettings.AddRangeAsync(pages);
    }

    private async Task SeedNavItemsAsync()
    {
        if (await _context.NavItems.AnyAsync()) return;

        var items = new List<NavItem>
        {
            new() { Label = "About", MobileLabel = "About Overview", Url = "./", Icon = "person", DataPage = "index", SortOrder = 1 },
            new() { Label = "Resume & Skills", MobileLabel = "Resume & Skills", Url = "resume", Icon = "description", DataPage = "resume", SortOrder = 2 },
            new() { Label = "Featured Works", MobileLabel = "Featured Works", Url = "portfolio", Icon = "layers", DataPage = "portfolio", SortOrder = 3 },
            new() { Label = "Articles", MobileLabel = "Articles & Insights", Url = "articles", Icon = "edit_note", DataPage = "articles", SortOrder = 4 },
            new() { Label = "Contact", MobileLabel = "Contact Inquiries", Url = "contact", Icon = "mail", DataPage = "contact", SortOrder = 5 }
        };

        await _context.NavItems.AddRangeAsync(items);
    }
}
