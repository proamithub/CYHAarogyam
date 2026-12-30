using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;

namespace CYHAarogyam.Services.Fallback;

/// <summary>
/// Isolated 1–2 item sample fallback used ONLY when SQL Server is unavailable or not yet attached.
/// When SQL Server is connected, all data comes directly from dbo.usp_* Stored Procedures.
/// </summary>
internal static class SampleFallbackData
{
    public static Dictionary<string, string> Settings() => new(StringComparer.OrdinalIgnoreCase)
    {
        ["ClinicName"] = "Aarogyam Shri Ayurveda & Research Centre",
        ["ShortBrandName"] = "Aarogyam Shri Ayurveda",
        ["SanskritTagline"] = "स्वस्थस्य स्वास्थ्य रक्षणम्",
        ["HeroHeadline"] = "Treatment that removes the cause, not just the symptom",
        ["HeroSubtitle"] = "Doctor-led consultation, a treatment plan written for your Prakriti, and therapy rooms run by trained Panchakarma technicians — combining 5,000 years of Ayurvedic wisdom with modern diagnostics.",
        ["Address"] = "Plot No. 146/2, Samne Ghat, Lanka Main Road, near BHU Trauma Centre, Varanasi, Uttar Pradesh, India",
        ["PhoneNumber"] = "8005252168",
        ["WhatsAppNumber"] = "917309920930",
        ["Email"] = "care@aarogyamshriayurveda.com",
        ["ClinicHours"] = "Daily, 9:00 am – 7:00 pm",
        ["GoogleRating"] = "4.8",
        ["GoogleReviewCount"] = "101+",
        ["HappyPatientsCount"] = "10,000+",
        ["YearsOfPractice"] = "15+",
        ["PatientSatisfaction"] = "95%+",
        ["TreatmentsCount"] = "25+",
        ["YouTubeUrl"] = "https://www.youtube.com/@arogyamshriayurvedaandrese7270",
        ["FacebookUrl"] = "https://www.facebook.com/AarogyamShri.RealAyurveda/videos/"
    };

    public static IReadOnlyList<CategoryDto> Categories(string moduleType) => moduleType switch
    {
        ModuleTypes.Therapy =>
        [
            new() { Id = 1, ModuleType = ModuleTypes.Therapy, Name = "Panchakarma Therapies", Slug = "panchakarma-therapies", DisplayOrder = 1 }
        ],
        ModuleTypes.Treatment =>
        [
            new() { Id = 6, ModuleType = ModuleTypes.Treatment, Name = "Piles, Fissure & Fistula Care", Slug = "piles-fissure-fistula-care", DisplayOrder = 1 },
            new() { Id = 7, ModuleType = ModuleTypes.Treatment, Name = "Digestive Health Consultation", Slug = "digestive-health-consultation", DisplayOrder = 2 }
        ],
        ModuleTypes.Blog =>
        [
            new() { Id = 14, ModuleType = ModuleTypes.Blog, Name = "Ayurveda & Therapy Education", Slug = "ayurveda-therapy-education", DisplayOrder = 1 },
            new() { Id = 16, ModuleType = ModuleTypes.Blog, Name = "Everyday Wellness", Slug = "everyday-wellness", DisplayOrder = 2 }
        ],
        ModuleTypes.Product =>
        [
            new() { Id = 17, ModuleType = ModuleTypes.Product, Name = "Digestive & Gut Care", Slug = "digestive-gut-care", DisplayOrder = 1 }
        ],
        _ => []
    };

    public static IReadOnlyList<TherapySummaryDto> Therapies() =>
    [
        new()
        {
            Id = 1, CategoryId = 1, CategoryName = "Panchakarma Therapies", CategorySlug = "panchakarma-therapies",
            Title = "Abhyanga (Ayurvedic Oil Massage)", Slug = "abhyanga-ayurveda-oil-massage",
            ShortSummary = "Warm medicated-oil full-body massage designed to calm Vata, ease stiffness, and nourish tissues.",
            PricePerSitting = 1200, DurationText = "45–60 min", ImageUrl = "/images/therapies/abhyanga.svg", IsFeaturedDaily = true, DisplayOrder = 1
        },
        new()
        {
            Id = 2, CategoryId = 1, CategoryName = "Panchakarma Therapies", CategorySlug = "panchakarma-therapies",
            Title = "Shirodhara", Slug = "shirodhara-therapy",
            ShortSummary = "Continuous rhythmic pouring of warm medicated oil over the forehead for deep mental calm.",
            PricePerSitting = 1600, DurationText = "45 min", ImageUrl = "/images/therapies/shirodhara.svg", IsFeaturedDaily = true, DisplayOrder = 2
        }
    ];

    public static IReadOnlyList<TreatmentSummaryDto> Treatments() =>
    [
        new()
        {
            Id = 1, CategoryId = 6, CategoryName = "Piles, Fissure & Fistula Care", CategorySlug = "piles-fissure-fistula-care",
            Title = "Piles (Bawasir) Treatment", Slug = "piles-bawasir-treatment",
            ShortSummary = "Non-surgical herbal & Kshar-guided care targeting constipation, bleeding, and venous swelling.",
            StartingPrice = 500, ImageUrl = "/images/treatments/piles.svg", IsFeaturedTop = true, DisplayOrder = 1
        },
        new()
        {
            Id = 2, CategoryId = 7, CategoryName = "Digestive Health Consultation", CategorySlug = "digestive-health-consultation",
            Title = "Fatty Liver Treatment", Slug = "fatty-liver-treatment",
            ShortSummary = "Liver-protective herbs and metabolic detox to reverse Grade 1–2 fatty infiltration naturally.",
            StartingPrice = 500, ImageUrl = "/images/treatments/fatty-liver.svg", IsFeaturedTop = true, DisplayOrder = 2
        }
    ];

    public static IReadOnlyList<DoctorDto> Doctors() =>
    [
        new()
        {
            Id = 1, FullName = "Dr. Arvind Kumar Sharma", Slug = "dr-arvind-kumar-sharma",
            Qualification = "BAMS, MS (Ayurveda — Shalya Tantra)", Specialization = "Piles, Fissure, Fistula & Kshar Sutra Specialist",
            City = "Varanasi", ExperienceYears = 15,
            Bio = "Senior Shalya Tantra consultant specializing in classical Kshar Sutra therapy for complex fistula-in-ano and piles.",
            ConsultationTiming = "Mon–Sat: 9:30 AM – 7:00 PM", PhotoUrl = "/images/doctors/doctor-male.svg", IsFeatured = true, DisplayOrder = 1, IsActive = true
        },
        new()
        {
            Id = 2, FullName = "Dr. Meenakshi Tiwari", Slug = "dr-meenakshi-tiwari",
            Qualification = "BAMS, MD (Ayurveda — Kayachikitsa)", Specialization = "Digestive Health, Liver Care & PCOD/Hormonal Balance",
            City = "Varanasi", ExperienceYears = 12,
            Bio = "Kayachikitsa physician focused on root-cause management of fatty liver, IBS, hyperacidity, and hormonal balance.",
            ConsultationTiming = "Daily: 10:00 AM – 6:30 PM", PhotoUrl = "/images/doctors/doctor-female.svg", IsFeatured = true, DisplayOrder = 2, IsActive = true
        }
    ];

    public static IReadOnlyList<BlogPostSummaryDto> Blogs() =>
    [
        new()
        {
            Id = 1, CategoryId = 14, CategoryName = "Ayurveda & Therapy Education", CategorySlug = "ayurveda-therapy-education",
            Title = "वात, पित्त और कफ क्या हैं? आसान भाषा में त्रिदोष को समझें", Slug = "what-are-vata-pitta-kapha-hindi",
            LanguageCode = "hi", Excerpt = "आयुर्वेद में शरीर की प्रकृति और रोगों की जड़ को समझने के लिए वात, पित्त और कफ की भूमिका जानें।",
            AuthorName = "डॉ. मीनाक्षी तिवारी", PublishedDate = new DateTime(2026, 10, 6), ReadMinutes = 4,
            ImageUrl = "/images/blog/tridosha.svg", IsEditorsPick = false
        },
        new()
        {
            Id = 2, CategoryId = 16, CategoryName = "Everyday Wellness", CategorySlug = "everyday-wellness",
            Title = "Ayurveda and Everyday Wellness: Make Changes That Fit Your Routine", Slug = "ayurveda-everyday-wellness-routine",
            LanguageCode = "en", Excerpt = "Why sustainable Ayurvedic health comes from simple shifts in sleep, warm food, and daily rhythm.",
            AuthorName = "Aarogyam Editorial Team", PublishedDate = new DateTime(2026, 10, 12), ReadMinutes = 5,
            ImageUrl = "/images/blog/wellness.svg", IsEditorsPick = true
        }
    ];

    public static IReadOnlyList<TestimonialDto> Testimonials() =>
    [
        new()
        {
            Id = 1, PatientName = "Gaurav Dubey", ConditionTreated = "Piles & Digestive Care", Rating = 5,
            ReviewText = "Best Ayurvedic hospital in Varanasi for piles and digestive troubles. Doctors listen patiently and explain every detail clearly.",
            SourcePlatform = "Google", ReviewDateLabel = "2 months ago", IsFeaturedHome = true, DisplayOrder = 1
        },
        new()
        {
            Id = 2, PatientName = "Shivam Kumar", ConditionTreated = "Fistula — Kshar Sutra", Rating = 5,
            ReviewText = "Very good experience for Kshar Sutra treatment. Clean therapy rooms, supportive doctors, and steady recovery.",
            SourcePlatform = "Google", ReviewDateLabel = "3 months ago", IsFeaturedHome = true, DisplayOrder = 2
        }
    ];

    public static IReadOnlyList<ProductSummaryDto> Products() =>
    [
        new()
        {
            Id = 1, CategoryId = 17, CategoryName = "Digestive & Gut Care", CategorySlug = "digestive-gut-care",
            Name = "Classical Triphala Churna", Slug = "classical-triphala-churna",
            ShortSummary = "Fine-milled Amalaki, Bibhitaki & Haritaki blend for gentle daily bowel regularity and gut detox.",
            Price = 180, Mrp = 220, PackSize = "100 g", ImageUrl = "/images/products/churna.svg", InStock = true, DisplayOrder = 1
        },
        new()
        {
            Id = 2, CategoryId = 17, CategoryName = "Digestive & Gut Care", CategorySlug = "digestive-gut-care",
            Name = "Avipattikar Churna", Slug = "avipattikar-churna",
            ShortSummary = "Cooling Pitta-balancing herbal powder for sour acidity, heartburn, and sluggish appetite.",
            Price = 195, Mrp = 230, PackSize = "100 g", ImageUrl = "/images/products/churna.svg", InStock = true, DisplayOrder = 2
        }
    ];

    public static IReadOnlyList<FaqItemDto> Faqs() =>
    [
        new() { Id = 1, ModuleType = ModuleTypes.Home, Question = "How do I book an Ayurvedic consultation?", Answer = "Click Book Free Consultation anywhere on the website, choose In-Person or Online, or call +91-8005252168.", DisplayOrder = 1 },
        new() { Id = 2, ModuleType = ModuleTypes.Home, Question = "What is the difference between Panchakarma and a spa massage?", Answer = "Panchakarma is a physician-diagnosed clinical detox and rejuvenation protocol matched to your Prakriti and Dosha imbalance.", DisplayOrder = 2 },
        new() { Id = 3, ModuleType = ModuleTypes.Home, Question = "Are therapy prices transparent before starting treatment?", Answer = "Yes. Every therapy displays per-sitting pricing upfront and doctors share an itemized care plan.", DisplayOrder = 3 }
    ];

    public static HomeDashboardDto HomeDashboard() => new()
    {
        Settings = Settings(),
        TopTreatments = Treatments(),
        DailyTherapies = Therapies(),
        Testimonials = Testimonials(),
        LatestBlogs = Blogs(),
        Faqs = Faqs()
    };

    public static IReadOnlyList<ConsultationResultDto> SampleLeads() =>
    [
        new()
        {
            Id = 1, BookingCode = "CYH-SAMPLE-0001", FullName = "Sample Patient (Demo)",
            PhoneNumber = "9000000001", City = "Varanasi", PreferredMode = "In-Person",
            InterestModule = "Therapy", InterestTitle = "Abhyanga (Ayurvedic Oil Massage)",
            HealthConcern = "Sample record shown when SQL Server is not yet attached.",
            SourceChannel = "Web", Status = "Pending", CreatedAt = DateTime.UtcNow.AddHours(-2)
        },
        new()
        {
            Id = 2, BookingCode = "CYH-SAMPLE-0002", FullName = "Online Inquiry (Demo)",
            PhoneNumber = "9000000002", City = "Lucknow", PreferredMode = "Online",
            InterestModule = "Treatment", InterestTitle = "Piles (Bawasir) Treatment",
            HealthConcern = "Sample MobileApp inquiry.", SourceChannel = "MobileApp",
            Status = "Confirmed", CreatedAt = DateTime.UtcNow.AddDays(-1)
        }
    ];
}
