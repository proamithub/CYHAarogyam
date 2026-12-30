USE [CYHAarogyamDb];
GO

-- ============================================================================
-- Seed Data for CYHAarogyam (Idempotent Script)
-- ============================================================================

-- 1. Site Settings (Unified single source of truth)
MERGE dbo.SiteSettings AS target
USING (VALUES
    (N'ClinicName', N'Aarogyam Shri Ayurveda & Research Centre', N'Primary brand display name'),
    (N'ShortBrandName', N'Aarogyam Shri Ayurveda', N'Navbar & compact header name'),
    (N'SanskritTagline', N'स्वस्थस्य स्वास्थ्य रक्षणम्', N'Hero Sanskrit motto'),
    (N'HeroHeadline', N'Treatment that removes the cause, not just the symptom', N'Hero H1 title'),
    (N'HeroSubtitle', N'Doctor-led consultation, a treatment plan written for your Prakriti, and therapy rooms run by trained Panchakarma technicians — combining 5,000 years of Ayurvedic wisdom with modern diagnostics.', N'Hero subtitle'),
    (N'Address', N'Plot No. 146/2, Samne Ghat, Lanka Main Road, near BHU Trauma Centre, Varanasi, Uttar Pradesh, India', N'Primary clinic address'),
    (N'PhoneNumber', N'8005252168', N'Primary clinic telephone'),
    (N'WhatsAppNumber', N'917309920930', N'WhatsApp consultation number'),
    (N'Email', N'care@aarogyamshriayurveda.com', N'Clinic support email'),
    (N'ClinicHours', N'Daily, 9:00 am – 7:00 pm', N'Clinic visiting hours'),
    (N'GoogleRating', N'4.8', N'Verified Google review rating'),
    (N'GoogleReviewCount', N'101+', N'Google reviews badge count'),
    (N'HappyPatientsCount', N'10,000+', N'Happy patients served'),
    (N'YearsOfPractice', N'15+', N'Years of Ayurvedic clinical practice'),
    (N'PatientSatisfaction', N'95%+', N'Patient satisfaction score'),
    (N'TreatmentsCount', N'25+', N'Specialized treatment programs'),
    (N'YouTubeUrl', N'https://www.youtube.com/@arogyamshriayurvedaandrese7270', N'Official YouTube channel'),
    (N'FacebookUrl', N'https://www.facebook.com/AarogyamShri.RealAyurveda/videos/', N'Official Facebook page')
) AS src (SettingKey, SettingValue, Description)
ON target.SettingKey = src.SettingKey
WHEN MATCHED THEN
    UPDATE SET SettingValue = src.SettingValue, Description = src.Description, UpdatedAt = SYSUTCDATETIME()
WHEN NOT MATCHED THEN
    INSERT (SettingKey, SettingValue, Description)
    VALUES (src.SettingKey, src.SettingValue, src.Description);
GO

-- 2. Categories (Therapy, Treatment, Blog, Product)
IF NOT EXISTS (SELECT 1 FROM dbo.Categories)
BEGIN
    INSERT INTO dbo.Categories (ModuleType, Name, Slug, Description, DisplayOrder) VALUES
    -- Therapy Categories (5)
    (N'Therapy', N'Panchakarma Therapies', N'panchakarma-therapies', N'Classical five-fold Ayurvedic detoxification and rejuvenation procedures.', 1),
    (N'Therapy', N'Pain & Joint Therapies', N'pain-joint-therapies', N'Targeted warm-oil retention and herbal bolus therapies for spine and joints.', 2),
    (N'Therapy', N'Head, Eye & ENT Therapies', N'head-eye-ent-therapies', N'Restorative therapies for stress, sleep, eyesight, and sinus clarity.', 3),
    (N'Therapy', N'External Ayurveda Therapies', N'external-ayurveda-therapies', N'Nourishing topical therapies for skin, circulation, and muscular recovery.', 4),
    (N'Therapy', N'Panchakarma Consultation', N'panchakarma-consultation', N'Doctor-led Prakriti evaluation and structured detox planning.', 5),

    -- Treatment Categories (8)
    (N'Treatment', N'Piles, Fissure & Fistula Care', N'piles-fissure-fistula-care', N'Specialized ano-rectal evaluation and classical Kshar Sutra care.', 1),
    (N'Treatment', N'Digestive Health Consultation', N'digestive-health-consultation', N'Root-cause liver, acidity, IBS, and gut motility programs.', 2),
    (N'Treatment', N'Joint & Muscle Care', N'joint-muscle-care', N'Long-term Ayurvedic care for arthritis, sciatica, cervical, and back pain.', 3),
    (N'Treatment', N'Metabolic & Hormonal Health', N'metabolic-hormonal-health', N'Structured plans for diabetes, thyroid, PCOD/PCOS, and healthy metabolism.', 4),
    (N'Treatment', N'Skin & Hair Care', N'skin-hair-care', N'Blood-purifying and Dosha-balancing care for skin and scalp health.', 5),
    (N'Treatment', N'Kidney & Urinary Care', N'kidney-urinary-care', N'Supportive herbal protocols for renal stones and urinary comfort.', 6),
    (N'Treatment', N'Respiratory & Allergy Care', N'respiratory-allergy-care', N'Strengthening immunity and respiratory clearness across seasons.', 7),
    (N'Treatment', N'Lifestyle & Wellness Care', N'lifestyle-wellness-care', N'Dinacharya, sleep, stress, and seasonal Prakriti-aligned wellness.', 8),

    -- Blog Categories (3)
    (N'Blog', N'Ayurveda & Therapy Education', N'ayurveda-therapy-education', N'Understand Tridosha, Panchakarma, and classical healing principles.', 1),
    (N'Blog', N'Consultation Guides', N'consultation-guides', N'How to prepare for doctor visits, Nadi Pariksha, and Kshar Sutra care.', 2),
    (N'Blog', N'Everyday Wellness', N'everyday-wellness', N'Practical Indian diet, seasonal routines, and daily balance tips.', 3),

    -- Product Categories (4)
    (N'Product', N'Digestive & Gut Care', N'digestive-gut-care', N'Classical churnas and herbal blends for daily digestive balance.', 1),
    (N'Product', N'Joint & Pain Oils', N'joint-pain-oils', N'Medicated tailas prepared via traditional Sneha Kalpana.', 2),
    (N'Product', N'Immunity & Rasayana', N'immunity-rasayana', N'Rejuvenating classical formulations for vitality and resilience.', 3),
    (N'Product', N'Skin & Rectal Care', N'skin-rectal-care', N'Soothing topical oils and herbal care formulations.', 4);
END
GO

-- 3. Therapies (24 Classical & External Therapies)
IF NOT EXISTS (SELECT 1 FROM dbo.Therapies)
BEGIN
    DECLARE @CatPanchakarma INT = (SELECT Id FROM dbo.Categories WHERE ModuleType = N'Therapy' AND Slug = N'panchakarma-therapies');
    DECLARE @CatPain INT = (SELECT Id FROM dbo.Categories WHERE ModuleType = N'Therapy' AND Slug = N'pain-joint-therapies');
    DECLARE @CatHead INT = (SELECT Id FROM dbo.Categories WHERE ModuleType = N'Therapy' AND Slug = N'head-eye-ent-therapies');
    DECLARE @CatExternal INT = (SELECT Id FROM dbo.Categories WHERE ModuleType = N'Therapy' AND Slug = N'external-ayurveda-therapies');
    DECLARE @CatConsult INT = (SELECT Id FROM dbo.Categories WHERE ModuleType = N'Therapy' AND Slug = N'panchakarma-consultation');

    INSERT INTO dbo.Therapies
    (CategoryId, Title, Slug, ShortSummary, Description, HowItIsDone, Suitability, Precautions, Benefits, PricePerSitting, DurationText, ImageUrl, IconKey, IsFeaturedDaily, DisplayOrder)
    VALUES
    (@CatPanchakarma, N'Abhyanga (Ayurvedic Oil Massage)', N'abhyanga-ayurveda-oil-massage',
     N'Warm medicated-oil full-body massage designed to calm Vata, ease stiffness, and nourish tissues.',
     N'Abhyanga is a foundational Ayurvedic full-body therapeutic oleation performed with Prakriti-specific warm herbal oils to improve circulation, soothe nervous fatigue, and prepare the body for deeper Panchakarma.',
     N'Two trained therapists apply warm medicated oil in synchronized rhythmic strokes aligned with tissue channels, followed by brief rest for deep absorption.',
     N'Ideal for muscle stiffness, chronic fatigue, dry skin, Vata imbalance, and sleep disturbances.',
     N'Avoid immediately after heavy meals, during acute fever, or active indigestion.',
     N'Reduces stiffness|Improves blood & lymph circulation|Supports deep restful sleep|Nourishes skin and joints',
     1200.00, N'45–60 min', N'/images/therapies/abhyanga.svg', N'droplets', 1, 1),

    (@CatPanchakarma, N'Shirodhara', N'shirodhara-therapy',
     N'Continuous rhythmic pouring of warm medicated oil over the forehead for deep mental calm.',
     N'Shirodhara gently soothes the central nervous system by pouring a steady stream of lukewarm herbal oil over the Agnya Chakra (forehead) in a quiet therapy room.',
     N'You recline comfortably while temperature-controlled herbal oil flows rhythmically across the forehead for 35–45 minutes.',
     N'Recommended for chronic stress, anxiety, insomnia, tension headaches, and mental exhaustion.',
     N'Not advised during acute cold/congestion or fever.',
     N'Calms overactive mind|Promotes natural sleep cycle|Relieves stress headaches|Balances Prana Vayu',
     1600.00, N'45 min', N'/images/therapies/shirodhara.svg', N'sparkles', 1, 2),

    (@CatPain, N'Kati Basti (Lower Back Care)', N'kati-basti',
     N'Localized warm medicated-oil retention pool over the lumbar spine for back pain and sciatica.',
     N'Kati Basti builds a leak-proof herbal dough ring over the lower back and retains warm pain-relieving oils directly over affected vertebrae and muscles.',
     N'A black-gram dough reservoir is sealed on the lower back and filled repeatedly with warm medicated oil for 35–40 minutes.',
     N'Helpful for lower back pain, lumbar spondylosis, disc stiffness, and sciatica.',
     N'Avoid on broken skin or acute inflammatory infections.',
     N'Lubricates lumbar joints|Relieves muscle spasm|Eases radiating sciatic tension|Strengthens back tissues',
     1000.00, N'40 min', N'/images/therapies/kati-basti.svg', N'spine', 1, 3),

    (@CatPanchakarma, N'Swedana (Herbal Steam Therapy)', N'swedana-herbal-steam',
     N'Supervised herbal decoction steam chamber to open channels and loosen deep metabolic toxins.',
     N'Swedana uses medicated herbal steam while keeping the head cool, encouraging gentle perspiration after oil therapy to liquefy stagnation.',
     N'Seated inside an Ayurvedic steam box with head outside, herbal vapor warms the body evenly for 15–20 minutes.',
     N'Performed after Abhyanga for joint stiffness, respiratory heaviness, and detox prep.',
     N'Not suitable in uncontrolled hypertension, severe weakness, or pregnancy.',
     N'Opens micro-channels|Eases joint rigidity|Supports detox pathways|Lightens body heaviness',
     550.00, N'20–30 min', N'/images/therapies/swedana.svg', N'wind', 1, 4),

    (@CatHead, N'Shiroabhyanga (Head & Neck Massage)', N'shiroabhyanga',
     N'Therapeutic oil massage covering scalp, neck, and upper shoulders to release tension.',
     N'Shiroabhyanga nourishes hair roots, relaxes tight neck musculature, and refreshes sensory organs using cooling or nourishing classical oils.',
     N'Warm oil is massaged across cranial marma points, neck, and trapezius muscles.',
     N'Great for desk workers, eye strain, scalp dryness, and cervical tightness.',
     N'Avoid if experiencing acute sinus fever.',
     N'Releases neck & shoulder tension|Nourishes hair follicles|Refreshes mental clarity',
     550.00, N'30 min', N'/images/therapies/shiroabhyanga.svg', N'brain', 1, 5),

    (@CatPain, N'Janu Basti (Knee Joint Care)', N'janu-basti',
     N'Warm oil pooling around the knee joint to soothe osteoarthritis stiffness and crepitus.',
     N'Janu Basti delivers concentrated warmth and lubrication to knee cartilage, ligaments, and synovial space.',
     N'Herbal dough wells are placed over one or both knees and filled with warm medicated oil.',
     N'Recommended for knee osteoarthritis, age-related stiffness, and sports wear.',
     N'Not used on acute hot swollen joints before doctor evaluation.',
     N'Improves knee mobility|Reduces grinding discomfort|Strengthens surrounding muscles',
     900.00, N'40 min', N'/images/therapies/janu-basti.svg', N'activity', 1, 6),

    (@CatPain, N'Griva Basti (Cervical Spine Care)', N'griva-basti',
     N'Targeted warm-oil therapy over the cervical spine for neck pain and upper-limb tingling.',
     N'Griva Basti relieves stiffness around C1–C7 vertebrae caused by posture strain or cervical spondylosis.',
     N'A dough ring at the back of the neck holds warm medicated oil at a soothing steady temperature.',
     N'Helpful for cervical spondylosis, stiff neck, and shoulder radiation.',
     N'Performed only after doctor assessment of severe disc compression.',
     N'Relaxes cervical muscles|Improves neck rotation|Reduces nerve irritation',
     900.00, N'40 min', N'/images/therapies/griva-basti.svg', N'shield', 1, 7),

    (@CatPanchakarma, N'Nasya Therapy', N'nasya-therapy',
     N'Controlled nasal administration of medicated oils to clear head, sinus, and ENT channels.',
     N'In Ayurveda, the nose is the gateway to the head. Nasya clears stagnant Kapha and nourishes cranial nerves.',
     N'Gentle facial oil massage and mild steam precede measured herbal oil drops in each nostril.',
     N'Effective for chronic sinusitis, migraine, allergic rhinitis, and cervical stiffness.',
     N'Avoid immediately after bath, heavy food, or in infants.',
     N'Clears nasal & sinus congestion|Reduces migraine frequency|Sharpens sensory clarity',
     600.00, N'30 min', N'/images/therapies/nasya.svg', N'lungs', 1, 8),

    (@CatPanchakarma, N'Basti Therapy (Medicated Enema)', N'basti-therapy',
     N'Classical colon-directed herbal decoction and oil therapy considered half of Ayurvedic treatment.',
     N'Basti addresses aggravated Vata at its primary seat, supporting chronic neurological, joint, and gut conditions.',
     N'Administered carefully by trained clinical staff using warm herbal decoction or medicated oil.',
     N'Prescribed for arthritis, sciatica, chronic constipation, and neuromuscular disorders.',
     N'Strictly doctor-prescribed; not performed during active diarrhea or bleeding.',
     N'Pacifies systemic Vata|Restores bowel regularity|Supports joint & spine recovery',
     1500.00, N'45 min', N'/images/therapies/basti.svg', N'leaf', 1, 9),

    (@CatPain, N'Patra Pinda Sweda (Herbal Leaf Bolus)', N'patra-pinda-sweda',
     N'Heated herbal-leaf pouches dipped in warm oil to melt deep joint and muscle stiffness.',
     N'Fresh medicinal leaves sautéed with rock salt and herbs are tied in linen boluses and applied rhythmically over sore joints.',
     N'Warm herbal pouches are tapped and massaged smoothly across affected areas for 45 minutes.',
     N'Beneficial for frozen shoulder, arthritis, neuromuscular stiffness, and sports recovery.',
     N'Avoid on open wounds or acute febrile states.',
     N'Relieves deep muscle knots|Improves joint range of motion|Reduces chronic inflammation',
     1300.00, N'45 min', N'/images/therapies/patra-pinda.svg', N'flame', 1, 10),

    (@CatExternal, N'Padabhyanga (Foot Therapy)', N'padabhyanga',
     N'Grounding warm-oil foot massage stimulating vital marma points for sleep and eye health.',
     N'Padabhyanga relaxes tired feet, calms Vata, and supports restful sleep through classical marma stimulation.',
     N'Warm ghee or sesame-herbal oil is massaged carefully over soles, ankles, and calves.',
     N'Ideal for insomnia, foot fatigue, neuropathy comfort, and restlessness.',
     N'Avoid on active foot ulcers.',
     N'Induces calm sleep|Eases leg tiredness|Supports nerve relaxation',
     400.00, N'25 min', N'/images/therapies/abhyanga.svg', N'footprints', 0, 11),

    (@CatPanchakarma, N'Vamana (Therapeutic Emesis)', N'vamana-therapy',
     N'Doctor-supervised classical Kapha cleansing course for respiratory, skin, and metabolic balance.',
     N'Vamana is a structured multi-day Panchakarma detox beginning with internal oleation and steam before supervised Kapha elimination.',
     N'Requires 5–7 days preparation followed by monitored morning clinical procedure and Samsarjana diet.',
     N'Used for chronic asthma, psoriasis, recurring sinus allergies, and sluggish metabolism.',
     N'Performed strictly in-clinic under full physician supervision.',
     N'Deeply clears excess Kapha|Improves breathing & skin clarity|Resets metabolic balance',
     4000.00, N'7–10 days course', N'/images/therapies/swedana.svg', N'sparkles', 0, 12),

    (@CatPanchakarma, N'Virechana (Therapeutic Purgation)', N'virechana-therapy',
     N'Supervised Pitta-cleansing Panchakarma course targeting liver, gut, and skin inflammation.',
     N'Virechana clears excess Pitta and metabolic toxins safely from the liver and GI tract after proper preparatory oleation.',
     N'Includes preparatory Snehapana and Abhyanga-Swedana followed by gentle herbal purgation and recovery diet.',
     N'Recommended for fatty liver, chronic skin flare-ups, hyperacidity, and Pitta disorders.',
     N'Requires doctor fitness screening prior to initiation.',
     N'Detoxifies liver & blood|Calms chronic skin flare-ups|Restores digestive fire',
     3200.00, N'7–10 days course', N'/images/therapies/basti.svg', N'leaf', 0, 13),

    (@CatPanchakarma, N'Raktamokshana (Blood Purification)', N'raktamokshana-therapy',
     N'Classical localized blood-cleansing procedure for stubborn skin and inflammatory conditions.',
     N'Performed cleanly under strict clinical asepsis to relieve localized stagnation and Pitta-Rakta aggravation.',
     N'Physician-administered sterile Jalaukavacharana or localized therapy based on condition.',
     N'Helpful for localized eczema, non-healing skin plaques, and painful gout.',
     N'Not performed in anemia or bleeding disorders.',
     N'Relieves localized inflammation|Supports chronic skin healing|Reduces congestion',
     1800.00, N'45 min', N'/images/therapies/nasya.svg', N'droplets', 0, 14),

    (@CatHead, N'Netra Tarpana (Eye Rejuvenation)', N'netra-tarpana',
     N'Nourishing medicated-ghee bath around the eyes to soothe dryness and digital eye strain.',
     N'Warm herbal ghee held over closed and blinking eyes relieves dryness, burning, and screen fatigue.',
     N'Soft dough rings surround both eye sockets and hold lukewarm Triphala/Jeevaniya ghrita for 20 minutes.',
     N'Great for dry eyes, heavy screen use, and early refractive strain.',
     N'Avoid during active eye infections or conjunctivitis.',
     N'Lubricates dry eyes|Relieves burning & fatigue|Nourishes optic nerves',
     900.00, N'30 min', N'/images/therapies/shirodhara.svg', N'eye', 0, 15),

    (@CatHead, N'Karna Purana (Ear Oil Therapy)', N'karna-purana',
     N'Gentle filling of ears with lukewarm medicated oil for ear dryness, ringing, and jaw tension.',
     N'Calms Vata in the ear canal and temporomandibular region using gentle herbal oils.',
     N'After soft ear massage, warm oil is gently instilled while resting comfortably on each side.',
     N'Useful for ear dryness, mild tinnitus support, and Vata earache.',
     N'Contraindicated in perforated eardrum or ear discharge.',
     N'Nourishes ear canals|Eases jaw stiffness|Supports auditory comfort',
     500.00, N'20 min', N'/images/therapies/nasya.svg', N'ear', 0, 16),

    (@CatHead, N'Takradhara (Medicated Buttermilk Stream)', N'takradhara',
     N'Cooling herbal buttermilk forehead stream ideal for Pitta stress, psoriasis, and scalp heat.',
     N'Takradhara replaces oil with specially prepared Amalaki-infused buttermilk for intense cooling calm.',
     N'Cool medicated buttermilk is poured in a smooth rhythmic stream over the forehead.',
     N'Recommended for scalp psoriasis, premature greying stress, migraines, and hypertension support.',
     N'Avoid during acute cold or chills.',
     N'Cools excess head heat|Soothes psoriasis stress|Promotes deep tranquility',
     1500.00, N'45 min', N'/images/therapies/shirodhara.svg', N'droplets', 0, 17),

    (@CatHead, N'Shiro Pichu (Crown Oil Pad)', N'shiro-pichu',
     N'Warm medicated oil-soaked sterile gauze kept on the crown to soothe nerve strain and scalp dryness.',
     N'A gentle, non-invasive cranial therapy delivering sustained herbal nourishment through the scalp.',
     N'Sterile cotton pad soaked in warm Brahmi/Bala oil is retained gently at the vertex.',
     N'Suitable for headaches, insomnia, hair fall stress, and post-illness weakness.',
     N'Avoid if scalp has open sores.',
     N'Calms sensory nerves|Moisturizes dry scalp|Supports headache relief',
     650.00, N'30 min', N'/images/therapies/shiroabhyanga.svg', N'brain', 0, 18),

    (@CatExternal, N'Udwartana (Herbal Powder Massage)', N'udwartana-therapy',
     N'Invigorating upward dry-herb massage supporting fat metabolism, lymphatic flow, and skin tone.',
     N'Warm dry herbal powders are rubbed briskly in upward strokes to stimulate subcutaneous circulation and reduce Kapha.',
     N'Therapists apply warm Triphala-Kottamchukkadi herbal powders evenly across limbs and torso.',
     N'Ideal for weight management, sluggish metabolism, cellulite, and Kapha lethargy.',
     N'Not for fragile, very dry, or inflamed skin.',
     N'Boosts metabolic tone|Reduces heaviness & lethargy|Exfoliates & firms skin',
     1200.00, N'45 min', N'/images/therapies/abhyanga.svg', N'sparkles', 0, 19),

    (@CatExternal, N'Pizzichil (Royal Warm Oil Bath)', N'pizzichil-therapy',
     N'Continuous stream of warm medicated oil combined with synchronized massage for deep restoration.',
     N'Also known as Sarvanga Dhara, Pizzichil deeply nourishes muscles, joints, and nervous vitality.',
     N'Warm medicated oil is squeezed rhythmically from linen cloths over the entire body while massaging gently.',
     N'Recommended for chronic neuromuscular weakness, arthritis recovery, and rejuvenation.',
     N'Performed after medical fitness assessment.',
     N'Deep tissue nourishment|Protects joint mobility|Promotes systemic vitality',
     2200.00, N'60 min', N'/images/therapies/abhyanga.svg', N'droplets', 0, 20),

    (@CatExternal, N'Lepam (Medicated Herbal Paste)', N'lepam-therapy',
     N'Freshly prepared warm or cool herbal paste applied over swollen joints or skin patches.',
     N'Targeted external application formulated with anti-inflammatory herbs based on Dosha dominance.',
     N'Smooth herbal paste is applied evenly over the affected area and kept until semi-dry.',
     N'Useful for joint swelling, sprains, and localized inflammatory skin issues.',
     N'Remove immediately if unusual irritation occurs.',
     N'Reduces localized swelling|Soothes joint heat|Supports natural tissue repair',
     650.00, N'30 min', N'/images/therapies/patra-pinda.svg', N'leaf', 0, 21),

    (@CatExternal, N'Matra Basti (Nourishing Oil Enema)', N'matra-basti',
     N'Gentle small-volume medicated oil enema safe for daily Vata nourishment and joint comfort.',
     N'Unlike cleansing decoction Basti, Matra Basti uses a gentle 50–60 ml dose of warm medicated oil with no strict dietary fasting.',
     N'Administered comfortably in clinic after light meal and brief Abhyanga-Swedana.',
     N'Great for elderly joint dryness, chronic constipation, and lower back fatigue.',
     N'Avoid during acute diarrhea or indigestion.',
     N'Nourishes colon & spine|Relieves dry constipation|Gentle for long-term Vata care',
     850.00, N'30 min', N'/images/therapies/basti.svg', N'shield', 0, 22),

    (@CatPain, N'Prishtha Basti (Upper Back & Spine Care)', N'prishtha-basti',
     N'Warm medicated-oil retention over the thoracic spine to ease upper-back muscular tension.',
     N'Targets stiffness between the shoulder blades and thoracic spinal fatigue caused by long work hours.',
     N'Dough border is placed along the upper back and filled with warm analgesic herbal oil.',
     N'Ideal for posture stiffness, mid-back ache, and muscular tightness.',
     N'Avoid on open skin abrasions.',
     N'Eases thoracic tension|Improves upper body posture comfort|Relaxes tight paraspinal muscles',
     1000.00, N'40 min', N'/images/therapies/kati-basti.svg', N'spine', 0, 23),

    (@CatConsult, N'Panchakarma Prakriti & Detox Assessment', N'panchakarma-assessment',
     N'Detailed Nadi Pariksha and physician evaluation to design your exact Panchakarma schedule.',
     N'Before starting any therapy course, our senior Ayurvedic doctor evaluates your Prakriti, Vikriti, reports, and treatment goals.',
     N'Includes 30-minute consultation, Nadi Pariksha, individualized therapy roadmap, and transparent session cost breakdown.',
     N'Recommended for every new patient considering multi-day Panchakarma or chronic care.',
     N'Bring recent diagnostic reports and current medication list if available.',
     N'Clear Prakriti diagnosis|Personalized therapy selection|Transparent itemised cost estimate',
     500.00, N'30 min', N'/images/therapies/consultation.svg', N'stethoscope', 0, 24);
END
GO

-- 4. Treatments (24 Clinical Programs)
IF NOT EXISTS (SELECT 1 FROM dbo.Treatments)
BEGIN
    DECLARE @TrPiles INT = (SELECT Id FROM dbo.Categories WHERE ModuleType = N'Treatment' AND Slug = N'piles-fissure-fistula-care');
    DECLARE @TrDigest INT = (SELECT Id FROM dbo.Categories WHERE ModuleType = N'Treatment' AND Slug = N'digestive-health-consultation');
    DECLARE @TrJoint INT = (SELECT Id FROM dbo.Categories WHERE ModuleType = N'Treatment' AND Slug = N'joint-muscle-care');
    DECLARE @TrMetabolic INT = (SELECT Id FROM dbo.Categories WHERE ModuleType = N'Treatment' AND Slug = N'metabolic-hormonal-health');
    DECLARE @TrSkin INT = (SELECT Id FROM dbo.Categories WHERE ModuleType = N'Treatment' AND Slug = N'skin-hair-care');
    DECLARE @TrKidney INT = (SELECT Id FROM dbo.Categories WHERE ModuleType = N'Treatment' AND Slug = N'kidney-urinary-care');
    DECLARE @TrResp INT = (SELECT Id FROM dbo.Categories WHERE ModuleType = N'Treatment' AND Slug = N'respiratory-allergy-care');
    DECLARE @TrLife INT = (SELECT Id FROM dbo.Categories WHERE ModuleType = N'Treatment' AND Slug = N'lifestyle-wellness-care');

    INSERT INTO dbo.Treatments
    (CategoryId, Title, Slug, ShortSummary, SymptomsOverview, TreatmentApproach, DietAndLifestyle, StartingPrice, ImageUrl, IsFeaturedTop, DisplayOrder)
    VALUES
    -- Featured Top 8 on Homepage
    (@TrPiles, N'Piles (Bawasir) Treatment', N'piles-bawasir-treatment',
     N'Non-surgical herbal & Kshar-guided care targeting constipation, bleeding, and venous swelling.',
     N'Painful bowel movements, bright bleeding, prolapsed mass, itching, and chronic straining.',
     N'Root-cause Agni correction, stool-softening classical herbs, sitz baths, and selective Kshar Karma / Kshar Sutra when indicated.',
     N'High-fiber warm home meals, buttermilk, adequate water, avoiding spicy fried food and prolonged sitting.',
     500.00, N'/images/treatments/piles.svg', 1, 1),

    (@TrPiles, N'Fissure Treatment', N'fissure-treatment',
     N'Gentle healing of painful anal tears by softening stools, relaxing spasm, and promoting mucosal repair.',
     N'Sharp tearing pain during and after stool passage, burning sensation, and minor spotting.',
     N'Soothing Jatyadi medicated oil application, warm sitz therapy, mild laxative herbs, and sphincter-relaxing protocols.',
     N'Warm ghee with soft foods, soaked figs/raisins, avoiding dry snacks and straining.',
     500.00, N'/images/treatments/fissure.svg', 1, 2),

    (@TrPiles, N'Fistula (Bhagandar) — Kshar Sutra Therapy', N'fistula-kshar-sutra',
     N'Evidence-backed classical Kshar Sutra thread therapy for low-recurrence fistula tract healing.',
     N'Recurring perianal swelling, pus/serous discharge, tenderness, and recurrent sinus opening.',
     N'Detailed probing & MRI/tract review followed by weekly medicated Kshar Sutra replacement allowing simultaneous drainage and healing without damaging sphincter control.',
     N'Regular sitz bath hygiene, light digestible food, and scheduled weekly follow-ups.',
     500.00, N'/images/treatments/fistula.svg', 1, 3),

    (@TrDigest, N'Fatty Liver Treatment', N'fatty-liver-treatment',
     N'Liver-protective herbs and metabolic detox to reverse Grade 1–2 fatty infiltration naturally.',
     N'Heaviness in right upper abdomen, sluggish digestion, fatigue, elevated SGPT/SGOT, or ultrasound fatty liver findings.',
     N'Yakrit-protective classical herbs (Bhumi Amla, Kutki, Punarnava), Virechana planning where suitable, and insulin-sensitivity lifestyle correction.',
     N'Zero refined sugar, limited late-night meals, bitter greens, brisk daily walking.',
     500.00, N'/images/treatments/fatty-liver.svg', 1, 4),

    (@TrDigest, N'Jaundice & Liver Care', N'jaundice-liver-care',
     N'Physician-monitored Pitta-balancing liver recovery combining modern LFT tracking and classical herbs.',
     N'Yellowing of eyes/skin, dark urine, loss of appetite, nausea, and elevated bilirubin.',
     N'Careful evaluation of bilirubin and viral markers alongside safe Pitta-pacifying liver formulations and hydration guidance.',
     N'Oil-free light khichdi, sugarcane/pomegranate moderation as advised, complete rest, zero alcohol.',
     500.00, N'/images/treatments/jaundice.svg', 1, 5),

    (@TrDigest, N'Acidity & Gastric Problems', N'acidity-gastric-care',
     N'Restores natural stomach acid balance instead of lifelong acid suppression.',
     N'Heartburn, sour belching, bloating, chest heaviness after meals, and nausea.',
     N'Amlapitta-specific cooling formulations (Avipattikar, Kamdudha guidance), meal-timing reset, and gut mucosal soothing.',
     N'Fixed meal gaps, avoiding tea/coffee on empty stomach, cooling coriander-fennel water.',
     500.00, N'/images/treatments/acidity.svg', 1, 6),

    (@TrDigest, N'IBS & Constipation Care', N'ibs-constipation-care',
     N'Calms gut-brain sensitivity and irregular bowel habits (Grahani) with steady digestive healing.',
     N'Alternating loose stools and constipation, mucus in stool, abdominal cramps, and incomplete evacuation.',
     N'Takra-based gut probiotics, Bilva-Kutaj-Musta regimens, and stress-gut axis calming therapies like Shirodhara or Matra Basti.',
     N'Freshly cooked warm buttermilk, simple lunch, avoiding cold raw salads at night.',
     500.00, N'/images/treatments/ibs.svg', 1, 7),

    (@TrJoint, N'Arthritis & Knee Pain', N'arthritis-knee-pain',
     N'Combines anti-inflammatory herbs with Janu Basti and Basti therapies for joint preservation.',
     N'Knee stiffness, morning pain, swelling, stair-climbing discomfort, and creaking joints.',
     N'Distinguishing Amavata vs Sandhivata first, then tailoring Rasna-Guggulu herbs with Janu Basti, Patra Pinda Sweda, and Basti.',
     N'Warm cooked meals, turmeric-ginger warmth, avoiding cold refrigerated foods and high-impact strain.',
     500.00, N'/images/treatments/arthritis.svg', 1, 8),

    -- Additional 16 Comprehensive Programs
    (@TrJoint, N'Sciatica & Nerve Pain Care', N'sciatica-nerve-care',
     N'Relieves radiating lower-back to leg pain through Kati Basti and Vata-pacifying protocols.',
     N'Shooting pain from hip down one leg, numbness, tingling, and difficulty bending.',
     N'Spine-focused Kati Basti, Matra Basti, and nerve-soothing Rasna-Dashamoola medicines.',
     N'Firm mattress support, gentle doctor-approved stretches, avoiding sudden heavy lifting.',
     500.00, N'/images/treatments/arthritis.svg', 0, 9),

    (@TrJoint, N'Cervical & Back Pain Support', N'cervical-back-pain',
     N'Relieves neck stiffness, shoulder radiation, and posture strain via Griva Basti & Abhyanga.',
     N'Stiff neck, dizziness on turning, upper back ache, and arm heaviness.',
     N'Griva Basti, Patra Pinda Sweda, Nasya, and ergonomic routine guidance.',
     N'Eye-level screen setup, thin pillow support, gentle neck mobility.',
     500.00, N'/images/treatments/arthritis.svg', 0, 10),

    (@TrMetabolic, N'Diabetes & Blood Sugar Management', N'diabetes-care',
     N'Complementary Madhumeha care improving insulin response, energy, and long-term organ health.',
     N'High fasting/PP glucose, fatigue, frequent urination, and tingling in feet.',
     N'Prameha-targeted herbs alongside regular HbA1c tracking and physician coordination.',
     N'Millet-rich balanced plates, post-meal 15-minute walks, timely sleep.',
     500.00, N'/images/treatments/fatty-liver.svg', 0, 11),

    (@TrMetabolic, N'Thyroid Balance Support', N'thyroid-care',
     N'Supports metabolism, energy levels, and hormonal rhythm alongside TSH monitoring.',
     N'Weight fluctuation, hair thinning, cold intolerance, lethargy, or irregular cycles.',
     N'Kanchanar-Trikatu metabolic optimization, Udwartana/Nasya where suitable, and stress balance.',
     N'Consistent wake/sleep timing, warm freshly cooked meals, iodine-balanced nutrition.',
     500.00, N'/images/treatments/acidity.svg', 0, 12),

    (@TrMetabolic, N'PCOD / PCOS Hormonal Care', N'pcod-pcos-care',
     N'Addresses ovarian cycle regularity, metabolic insulin resistance, and Artava balance naturally.',
     N'Irregular periods, hormonal acne, facial hair, and weight gain.',
     N'Shatavari-Dashamoola hormonal support, Uttar/Matra Basti where indicated, and cycle tracking.',
     N'Low-glycemic home meals, strength/yoga movement, stress reduction.',
     500.00, N'/images/treatments/ibs.svg', 0, 13),

    (@TrMetabolic, N'Healthy Weight & Metabolism Plan', N'weight-metabolism-care',
     N'Sustainable Kapha-Medas balancing using Udwartana, Agni correction, and Indian meal plans.',
     N'Stubborn weight, daytime drowsiness, bloating, and slow digestion.',
     N'Digestive fire awakening, Udwartana powder therapy, and weekly lifestyle follow-ups.',
     N'Early light dinner before 8 PM, warm water sipping, active morning routine.',
     500.00, N'/images/treatments/fatty-liver.svg', 0, 14),

    (@TrSkin, N'Psoriasis & Eczema Ayurvedic Care', N'psoriasis-eczema-care',
     N'Blood-cleansing internal formulations and Takradhara/Virechana for long-term flare control.',
     N'Scaly dry patches, redness, intense itching, and seasonal recurrences.',
     N'Rakta-shodhana herbs, stress-calming Takradhara, and gentle non-steroid topical oils.',
     N'Avoid incompatible food combinations (Viruddha Ahara), sour fermented foods, and excess salt.',
     500.00, N'/images/treatments/acidity.svg', 0, 15),

    (@TrSkin, N'Acne & Skin Clarity Program', N'acne-skin-care',
     N'Clears Pitta-Rakta skin breakouts from within by cooling blood and balancing gut digestion.',
     N'Recurring pimples, post-acne marks, oily congestion, and facial heat.',
     N'Manjistha-Neem-Sariva protocols, gentle herbal Lepam, and hormonal/gut assessment.',
     N'Plenty of water, fresh fruits, avoiding late-night fried snacks.',
     500.00, N'/images/treatments/jaundice.svg', 0, 16),

    (@TrSkin, N'Hair Fall & Scalp Nourishment', N'hair-fall-care',
     N'Strengthens hair roots via Shiroabhyanga, Nasya, and Pitta-calming nutrition.',
     N'Excessive shedding, thinning crown, premature greying, and dry itchy scalp.',
     N'Bhringraj-Amalaki Rasayana, Nasya for scalp circulation, and stress sleep correction.',
     N'Protein-iron rich home diet, regular oiling, avoiding harsh chemical shampoos.',
     500.00, N'/images/treatments/acidity.svg', 0, 17),

    (@TrKidney, N'Kidney Stone (Pathri) Support', N'kidney-stone-care',
     N'Alkalizing herbal formulations supporting natural urinary passage and preventing stone recurrence.',
     N'Flank pain, burning urination, nausea, and ultrasound-detected small calculi.',
     N'Varuna-Gokshura-Pashanbheda regimens tailored by stone size and imaging review.',
     N'Measured hydration, kulthi dal guidance, limiting excess oxalate/salt.',
     500.00, N'/images/treatments/ibs.svg', 0, 18),

    (@TrKidney, N'UTI & Urinary Tract Care', N'uti-urinary-care',
     N'Cooling urinary-soothing herbs to relieve burning, urgency, and recurrent infections.',
     N'Painful burning micturition, frequent urge, lower abdominal discomfort.',
     N'Chandraprabha-Gokshura-Coriander cooling plans guided alongside urine reports.',
     N'Good hydration, hygiene, avoiding spicy sour irritants.',
     500.00, N'/images/treatments/jaundice.svg', 0, 19),

    (@TrResp, N'Asthma & Breathing Support', N'asthma-breathing-care',
     N'Strengthens airway immunity (Pranavaha Srotas) and reduces seasonal wheezing episodes.',
     N'Shortness of breath, morning cough, chest tightness, and dust triggers.',
     N'Vasaka-Sitopaladi-Agastya care combined with Swedana and selective Vamana planning.',
     N'Warm water, avoiding cold curd at night, gentle pranayama.',
     500.00, N'/images/treatments/ibs.svg', 0, 20),

    (@TrResp, N'Sinusitis & Dust Allergy Care', N'sinusitis-allergy-care',
     N'Clears blocked sinus cavities and sneezing cycles naturally with Nasya therapy.',
     N'Morning sneezing, forehead heaviness, post-nasal drip, and weather sensitivity.',
     N'Clinical Nasya course paired with facial herbal steam and immunity Rasayana.',
     N'Warm spices like turmeric-black pepper, avoiding iced drinks.',
     500.00, N'/images/treatments/acidity.svg', 0, 21),

    (@TrLife, N'Stress, Anxiety & Sleep Restoration', N'stress-sleep-care',
     N'Restorative mind-body care pairing Shirodhara and Brahmi-Ashwagandha routines.',
     N'Difficulty falling asleep, racing thoughts, burnout, and daytime tension.',
     N'Shirodhara + Padabhyanga sessions alongside adaptogenic Rasayana herbs.',
     N'Digital sunset 45 mins before bed, warm spiced milk, fixed sleep rhythm.',
     500.00, N'/images/treatments/ibs.svg', 0, 22),

    (@TrLife, N'Seasonal Panchakarma Detox Program', N'seasonal-panchakarma-detox',
     N'Doctor-designed 7 to 14 day purification reset aligned with seasonal Ritucharya.',
     N'Chronic sluggishness, brain fog, irregular digestion, and seasonal immunity dips.',
     N'Personalized blend of Abhyanga, Swedana, Virechana/Basti, and Samsarjana recovery.',
     N'Warm khichdi transition diet and paced post-detox rest.',
     1500.00, N'/images/treatments/fatty-liver.svg', 0, 23),

    (@TrLife, N'Prakriti Diet & Routine Consultation', N'prakriti-diet-consultation',
     N'Practical Indian daily eating and Dinacharya chart tailored to your unique body constitution.',
     N'Confusion around foods, mild bloating, low daily energy, and preventive wellness goals.',
     N'Full Nadi & Prakriti evaluation producing an easy household meal and habit chart.',
     N'Local seasonal produce, mindful meal timing, and Dosha-matched spice habits.',
     500.00, N'/images/treatments/acidity.svg', 0, 24);
END
GO

-- 5. Doctors (Specialist Profiles)
IF NOT EXISTS (SELECT 1 FROM dbo.Doctors)
BEGIN
    INSERT INTO dbo.Doctors
    (FullName, Slug, Qualification, Specialization, City, ExperienceYears, Bio, ConsultationTiming, PhotoUrl, IsFeatured, DisplayOrder)
    VALUES
    (N'Dr. Arvind Kumar Sharma', N'dr-arvind-kumar-sharma',
     N'BAMS, MS (Ayurveda — Shalya Tantra)', N'Piles, Fissure, Fistula & Kshar Sutra Specialist', N'Varanasi', 15,
     N'Senior Shalya Tantra consultant specializing in classical Kshar Sutra therapy for complex fistula-in-ano, chronic piles, and non-healing fissures with structured post-procedure follow-up.',
     N'Mon–Sat: 9:30 AM – 2:00 PM, 4:30 PM – 7:00 PM', N'/images/doctors/doctor-male.svg', 1, 1),

    (N'Dr. Meenakshi Tiwari', N'dr-meenakshi-tiwari',
     N'BAMS, MD (Ayurveda — Kayachikitsa)', N'Digestive Health, Liver Care & PCOD/Hormonal Balance', N'Varanasi', 12,
     N'Kayachikitsa physician focused on root-cause management of fatty liver, IBS, hyperacidity, thyroid balance, and women''s hormonal wellness combining Prakriti assessment with modern diagnostics.',
     N'Daily: 10:00 AM – 6:30 PM', N'/images/doctors/doctor-female.svg', 1, 2),

    (N'Dr. Raghavendra Mishra', N'dr-raghavendra-mishra',
     N'BAMS, MD (Panchakarma)', N'Classical Panchakarma, Arthritis & Spine Care', N'Varanasi', 11,
     N'Panchakarma specialist overseeing Vamana, Virechana, Basti, Shirodhara, and localized spine/joint Basti protocols for chronic orthopedic and neurological care.',
     N'Mon–Sun: 9:00 AM – 5:00 PM', N'/images/doctors/doctor-male.svg', 1, 3),

    (N'Dr.Anjali Pandey', N'dr-anjali-pandey',
     N'BAMS, PGDYN', N'Skin Care, Respiratory Allergies & Lifestyle Wellness', N'Varanasi', 8,
     N'Dedicated Ayurvedic consultant guiding psoriasis/eczema plans, chronic sinusitis Nasya courses, and practical Indian Dinacharya nutrition.',
     N'Tue–Sun: 11:00 AM – 7:00 PM', N'/images/doctors/doctor-female.svg', 0, 4);

    UPDATE dbo.Doctors SET FullName = N'Dr. Anjali Pandey' WHERE Slug = N'dr-anjali-pandey';
END
GO

-- 6. Blog Posts (Bilingual Hindi & English Articles)
IF NOT EXISTS (SELECT 1 FROM dbo.BlogPosts)
BEGIN
    DECLARE @BlogEdu INT = (SELECT Id FROM dbo.Categories WHERE ModuleType = N'Blog' AND Slug = N'ayurveda-therapy-education');
    DECLARE @BlogGuide INT = (SELECT Id FROM dbo.Categories WHERE ModuleType = N'Blog' AND Slug = N'consultation-guides');
    DECLARE @BlogWell INT = (SELECT Id FROM dbo.Categories WHERE ModuleType = N'Blog' AND Slug = N'everyday-wellness');

    INSERT INTO dbo.BlogPosts
    (CategoryId, Title, Slug, LanguageCode, Excerpt, AtAGlance, ContentHtml, AuthorName, PublishedDate, ReadMinutes, ImageUrl, IsEditorsPick, IsFeaturedHome)
    VALUES
    (@BlogWell, N'Ayurveda and Everyday Wellness: Make Changes That Fit Your Routine', N'ayurveda-everyday-wellness-routine', N'en',
     N'Discover why sustainable Ayurvedic health comes from simple, practical shifts in sleep, warm food, and daily rhythm rather than extreme rules.',
     N'Start with consistent meal gaps|Favor warm freshly cooked food|Align sleep before 10:30 PM|Adjust habits gradually with seasons',
     N'<h2 id="why-routine-matters">Why Daily Rhythm Matters More Than Strict Rules</h2><p>Ayurveda describes health as a living balance between your digestive fire (Agni), daily habits (Dinacharya), and mental calm. Most people struggle not because Ayurveda is complicated, but because they try to overhaul everything overnight.</p><h2 id="three-anchors">Three Simple Daily Anchors</h2><p>Focus on fixed lunch timing when digestion peaks, warm hydration over iced beverages, and a calming wind-down window before bed.</p><h2 id="seasonal-shift">Adapting Gently Across Seasons</h2><p>As weather shifts from humid monsoon to crisp winter or bright summer, small spice and oil adjustments keep Vata, Pitta, and Kapha comfortable naturally.</p>',
     N'Aarogyam Editorial Team', '2026-10-12', 5, N'/images/blog/wellness.svg', 1, 0),

    (@BlogEdu, N'वात, पित्त और कफ क्या हैं? आसान भाषा में त्रिदोष को समझें', N'what-are-vata-pitta-kapha-hindi', N'hi',
     N'आयुर्वेद में शरीर की प्रकृति और रोगों की जड़ को समझने के लिए वात, पित्त और कफ (त्रिदोष) की भूमिका को सरल उदाहरणों से जानें।',
     N'वात गति और तंत्रिका तंत्र को नियंत्रित करता है|पित्त पाचन, चयापचय और शरीर की ऊष्मा संभालता है|कफ शरीर को स्थिरता, चिकनाई और रोग प्रतिरोधक क्षमता देता है',
     N'<h2 id="tridosha-intro">त्रिदोष का मूल सिद्धांत क्या है?</h2><p>आयुर्वेद के अनुसार हमारा शरीर पंचमहाभूत (आकाश, वायु, अग्नि, जल और पृथ्वी) से बना है। इन्हीं के संयोग से तीन प्रमुख दोष—वात, पित्त और कफ—बनते हैं।</p><h2 id="vata-role">1. वात दोष (वायु + आकाश)</h2><p>श्वास, रक्त प्रवाह, जोड़ों की गति और मानसिक चंचलता वात से नियंत्रित होते हैं। असंतुलित होने पर गैस, कब्ज़, रूखापन और जोड़ों में दर्द बढ़ सकता है।</p><h2 id="pitta-role">2. पित्त दोष (अग्नि + जल)</h2><p>पाचन अग्नि, भूख, त्वचा की चमक और शरीर का तापमान पित्त के अधीन हैं। अधिक पित्त से एसिडिटी, जलन और चिड़चिड़ापन होता है।</p><h2 id="kapha-role">3. कफ दोष (जल + पृथ्वी)</h2><p>शरीर की मज़बूती, जोड़ों का स्नेहन और इम्युनिटी कफ से मिलती है। कफ बढ़ने पर भारीपन, आलस्य और साइनस जैसी समस्याएँ आ सकती हैं।</p>',
     N'डॉ. मीनाक्षी तिवारी', '2026-10-06', 4, N'/images/blog/tridosha.svg', 0, 1),

    (@BlogEdu, N'वात बढ़ने के लक्षण और उन्हें संतुलित करने के व्यावहारिक उपाय', N'symptoms-of-high-vata-hindi', N'hi',
     N'क्या आपको बार-बार पेट फूलना, रूखी त्वचा, नींद की कमी या जोड़ों में जकड़न महसूस होती है? जानिए वात असंतुलन के संकेत और घरेलू उपाय।',
     N'रूखापन, ठंड लगना और अनियमित पाचन वात के मुख्य संकेत हैं|गुनगुना भोजन, देसी घी और नियमित तेल मालिश (अभ्यंग) लाभकारी है|देर रात जागने और ठंडे बासी भोजन से बचें',
     N'<h2 id="vata-signs">वात बढ़ने के प्रमुख शारीरिक लक्षण</h2><p>जब शरीर में वात दोष बढ़ता है, तो सबसे पहले त्वचा और होंठों में रूखापन, पेट में गैस या कब्ज़, जोड़ों से चटकने की आवाज़ और हल्की नींद जैसी परेशानियाँ दिखती हैं।</p><h2 id="vata-balance">वात को शांत करने के आसान उपाय</h2><p>सुबह गुनगुना पानी पिएँ, भोजन में थोड़ा शुद्ध घी और अजवाइन-जीरा शामिल करें, तथा सप्ताह में कम से कम 2–3 बार गुनगुने तिल के तेल से अभ्यंग करें।</p>',
     N'डॉ. राघवेंद्र मिश्रा', '2026-10-06', 4, N'/images/blog/vata.svg', 0, 1),

    (@BlogEdu, N'पित्त बढ़ने के लक्षण और शांत करने के आयुर्वेदिक तरीके', N'symptoms-of-high-pitta-hindi', N'hi',
     N'सीने में जलन, खट्टी डकारें, त्वचा पर दाने और अधिक गुस्सा पित्त बढ़ने के संकेत हो सकते हैं। जानें इन्हें शांत रखने की दिनचर्या।',
     N'अत्यधिक गर्मी लगना, एसिडिटी और त्वचा में लालिमा पित्त वृद्धि दर्शाते हैं|धनिया-सौंफ का पानी, आंवला और मीठे फल पित्त को ठंडक देते हैं|तेज़ मिर्च-मसाले और खाली पेट चाय-कॉफी से परहेज़ करें',
     N'<h2 id="pitta-signs">पित्त असंतुलन को कैसे पहचानें?</h2><p>पित्त का स्वभाव उष्ण और तीक्ष्ण होता है। बढ़ने पर एसिडिटी, मुँह के छाले, आंखों में जलन, समय से पहले बाल झड़ना और चिड़चिड़ाहट महसूस होती है।</p><h2 id="pitta-care">पित्त संतुलन के सरल नियम</h2><p>भोजन समय पर करें, रात में भिगोई हुई सौंफ-धनिया का पानी लें, और अधिक तीखे, खट्टे व तले हुए पदार्थ कम करें। गंभीर स्थिति में विरेचन व चिकित्सकीय परामर्श उपयोगी होता है।</p>',
     N'डॉ. मीनाक्षी तिवारी', '2026-10-06', 4, N'/images/blog/pitta.svg', 0, 1),

    (@BlogGuide, N'Kshar Sutra vs Surgery: What Patients Should Know About Fistula Care', N'kshar-sutra-vs-surgery-fistula-guide', N'en',
     N'A clear, balanced overview of how classical Kshar Sutra heals anal fistula tracts gradually while protecting sphincter control.',
     N'Minimally invasive medicated linen thread protocol|Outpatient weekly follow-ups with daily mobility|Low recurrence rates compared to conventional excision',
     N'<h2 id="understanding-fistula">Understanding Fistula-in-Ano (Bhagandar)</h2><p>Anal fistula is an abnormal tunnel connecting the anal canal to the skin outside. Because it involves delicate sphincter muscles, preserving continence is critical.</p><h2 id="how-kshar-sutra-works">How Kshar Sutra Works</h2><p>The medicated thread gently cuts, drains, and promotes healthy granulation tissue simultaneously from inside out, minimizing tissue trauma and recurrence.</p>',
     N'Dr. Arvind Kumar Sharma', '2026-09-25', 6, N'/images/blog/kshar-sutra.svg', 0, 0),

    (@BlogGuide, N'What Happens During Your First Panchakarma Consultation?', N'first-panchakarma-consultation-guide', N'en',
     N'Wondering how Nadi Pariksha works and whether you actually need full Panchakarma or just targeted therapies? Here is what to expect.',
     N'Complete medical history and report review|Prakriti & Agni assessment via Nadi Pariksha|Written itemized care plan with transparent session pricing',
     N'<h2 id="step-by-step">Step-by-Step First Visit</h2><p>Your physician begins by listening to your symptom history, daily diet, sleep pattern, and past diagnostic reports before performing pulse and physical evaluation.</p><h2 id="transparent-plan">Clear Choices & Cost Transparency</h2><p>Not everyone needs intensive Panchakarma. You receive honest guidance on whether external therapies, oral formulations, or a short detox course fits best.</p>',
     N'Dr. Raghavendra Mishra', '2026-09-18', 5, N'/images/blog/wellness.svg', 0, 0);
END
GO

-- 7. Testimonials (Verified Patient & Google Reviews)
IF NOT EXISTS (SELECT 1 FROM dbo.Testimonials)
BEGIN
    INSERT INTO dbo.Testimonials
    (PatientName, ConditionTreated, Rating, ReviewText, SourcePlatform, ReviewDateLabel, IsFeaturedHome, DisplayOrder)
    VALUES
    (N'Gaurav Dubey', N'Piles & Digestive Care', 5,
     N'Best Ayurvedic hospital in Varanasi for piles and digestive troubles. Doctors listen patiently, explain every detail clearly, and never rush unnecessary treatments.',
     N'Google', N'2 months ago', 1, 1),
    (N'Shivam Kumar', N'Fistula — Kshar Sutra', 5,
     N'Very good experience for Kshar Sutra treatment. Clean therapy rooms, supportive doctors, and steady recovery without complications.',
     N'Google', N'3 months ago', 1, 2),
    (N'Anjali Kumari', N'Panchakarma & Joint Care', 5,
     N'Calm environment and trained Panchakarma staff. My mother felt remarkable relief in knee stiffness after Janu Basti and personalized medication.',
     N'Google', N'1 month ago', 1, 3),
    (N'Mayank Kumar Mishra', N'Acidity & Liver Care', 5,
     N'Authentic Ayurveda combined with proper review of blood reports. My chronic acidity and bloating improved steadily within weeks.',
     N'Google', N'4 months ago', 1, 4),
    (N'Pawan Yadav', N'Fissure & Gut Health', 5,
     N'Honest consultation and practical diet guidance. The clinic team followed up consistently until complete recovery.',
     N'Google', N'5 months ago', 1, 5),
    (N'Ayatullah', N'Piles Treatment', 5,
     N'Very hygienic clinic near BHU Trauma Centre with transparent fees and genuine care from consultation to recovery.',
     N'Google', N'6 months ago', 1, 6),
    (N'Samim Ahmad', N'Panchakarma & Stress Care', 5,
     N'Shirodhara and Abhyanga sessions were genuinely restorative. Felt much calmer and slept better from the first few sittings.',
     N'Google', N'3 months ago', 1, 7);
END
GO

-- 8. Products (Ayurvedic Shop Catalog)
IF NOT EXISTS (SELECT 1 FROM dbo.Products)
BEGIN
    DECLARE @PrGut INT = (SELECT Id FROM dbo.Categories WHERE ModuleType = N'Product' AND Slug = N'digestive-gut-care');
    DECLARE @PrOil INT = (SELECT Id FROM dbo.Categories WHERE ModuleType = N'Product' AND Slug = N'joint-pain-oils');
    DECLARE @PrImm INT = (SELECT Id FROM dbo.Categories WHERE ModuleType = N'Product' AND Slug = N'immunity-rasayana');
    DECLARE @PrSkin INT = (SELECT Id FROM dbo.Categories WHERE ModuleType = N'Product' AND Slug = N'skin-rectal-care');

    INSERT INTO dbo.Products
    (CategoryId, Name, Slug, ShortSummary, Description, KeyIngredients, DosageNote, Price, Mrp, PackSize, ImageUrl, InStock, DisplayOrder)
    VALUES
    (@PrGut, N'Classical Triphala Churna', N'classical-triphala-churna',
     N'Fine-milled Amalaki, Bibhitaki & Haritaki blend for gentle daily bowel regularity and gut detox.',
     N'Prepared in classical 1:2:4 proportion from shade-dried fruits to support digestive motility without harsh habit-forming laxatives.',
     N'Amalaki (Emblica officinalis), Bibhitaki (Terminalia bellirica), Haritaki (Terminalia chebula)',
     N'1/2 to 1 tsp with lukewarm water at bedtime or as advised by physician.', 180.00, 220.00, N'100 g', N'/images/products/churna.svg', 1, 1),

    (@PrImm, N'Ashwagandha Rasayana', N'ashwagandha-rasayana',
     N'Root-based adaptogenic formulation supporting stamina, stress resilience, and sound sleep.',
     N'Pure Nagori Ashwagandha root preparation formulated to nourish neuromuscular vitality and calm elevated Vata.',
     N'Withania somnifera (Ashwagandha Root), Yashtimadhu',
     N'1 tablet or 1/2 tsp twice daily with warm milk or water after meals.', 320.00, 380.00, N'60 Tablets', N'/images/products/rasayana.svg', 1, 2),

    (@PrSkin, N'Jatyadi Taila (Soothing Healing Oil)', N'jatyadi-taila',
     N'Classical external herbal oil supporting fissure comfort, minor wounds, and local tissue repair.',
     N'Time-tested topical formulation prepared in sesame oil with Neem, Haridra, Jati, and Daruharidra.',
     N'Jati, Nimba, Patola, Haridra, Daruharidra, Tuttha, Sesame Oil',
     N'For external application only after warm sitz bath or as directed.', 210.00, 250.00, N'50 ml', N'/images/products/taila.svg', 1, 3),

    (@PrOil, N'Mahanarayana Taila (Joint & Muscle Oil)', N'mahanarayana-taila',
     N'Deep-penetrating warm-massage oil for knee stiffness, lower back ache, and muscle fatigue.',
     N'Prepared with 30+ Vata-pacifying roots including Dashamoola, Bala, and Ashwagandha for Abhyanga and localized Basti.',
     N'Shatavari, Bala, Ashwagandha, Bilva, Dashamoola, Til Taila',
     N'Warm slightly and massage gently over affected joints twice daily.', 360.00, 420.00, N'100 ml', N'/images/products/taila.svg', 1, 4),

    (@PrGut, N'Avipattikar Churna', N'avipattikar-churna',
     N'Cooling Pitta-balancing herbal powder for sour acidity, heartburn, and sluggish appetite.',
     N'Balanced blend of Trivrit, Ela, Patra, Nagarmotha, and Mishri to neutralize excess stomach heat comfortably.',
     N'Trivrit, Amalaki, Pippali, Maricha, Shunthi, Ela, Lavanga',
     N'1/2 tsp before meals with normal water or as advised.', 195.00, 230.00, N'100 g', N'/images/products/churna.svg', 1, 5),

    (@PrImm, N'Aarogyam Immunity Chyawanprash', N'aarogyam-immunity-chyawanprash',
     N'Traditional wild-Amla Rasayana jam crafted with pure cow ghee, honey, and warming spices.',
     N'Rich source of natural antioxidants and rejuvenating herbs supporting seasonal respiratory immunity for the whole family.',
     N'Fresh Amalaki, Ashwagandha, Guduchi, Pippali, Shatavari, Cow Ghee, Honey',
     N'1 tsp every morning followed by warm milk or water.', 450.00, 520.00, N'500 g', N'/images/products/rasayana.svg', 1, 6);
END
GO

-- 9. FAQs (20+ Comprehensive Home FAQs + Sample Therapy/Treatment FAQs)
IF NOT EXISTS (SELECT 1 FROM dbo.Faqs)
BEGIN
    INSERT INTO dbo.Faqs (ModuleType, ReferenceId, Question, Answer, DisplayOrder) VALUES
    (N'Home', NULL, N'How do I book an Ayurvedic consultation at Aarogyam Shri Ayurveda?', N'You can click "Book Appointment" or "Book Free Consultation" anywhere on the website, fill in your name and phone number, or call us directly at 8005252168 between 9:00 am and 7:00 pm.', 1),
    (N'Home', NULL, N'Where is the clinic located in Varanasi?', N'Our clinic is located at Plot No. 146/2, Samne Ghat, Lanka Main Road, near BHU Trauma Centre, Varanasi, Uttar Pradesh.', 2),
    (N'Home', NULL, N'Do you offer online video or phone consultations?', N'Yes. Patients outside Varanasi or preferring remote follow-up can choose "Online" consultation mode while booking, and our doctors review reports digitally.', 3),
    (N'Home', NULL, N'Is the first initial consultation really free?', N'Yes, your initial inquiry & guidance consultation to understand your concern and treatment direction is free of booking charges. Specific detailed procedure assessments or in-person Panchakarma plans are explained transparently upfront.', 4),
    (N'Home', NULL, N'What is the difference between Panchakarma and a regular spa massage?', N'Spa massages focus only on temporary surface relaxation. Panchakarma is a physician-diagnosed medical therapy protocol tailored to your Prakriti and Dosha imbalance using authentic medicated oils and decoctions.', 5),
    (N'Home', NULL, N'How are therapies like Abhyanga and Shirodhara customized for each patient?', N'Before any session, the doctor checks your Prakriti, pulse (Nadi Pariksha), and health history to select the exact herbal oil, temperature, and number of sittings.', 6),
    (N'Home', NULL, N'Do I need to bring my previous lab reports or prescriptions?', N'Yes, bringing recent blood tests, ultrasound/MRI scans, and your current medicine list helps our doctors coordinate Ayurvedic care safely alongside modern diagnostics.', 7),
    (N'Home', NULL, N'How does Kshar Sutra work for Fistula (Bhagandar) and Piles?', N'Kshar Sutra uses a specially medicated herbal thread that gradually cuts, drains, and heals the fistula tract from the inside out while preserving sphincter muscle control and minimizing recurrence.', 8),
    (N'Home', NULL, N'Will I need hospital admission for Kshar Sutra or Panchakarma therapies?', N'Most external therapies (Abhyanga, Shirodhara, Kati Basti) and Kshar Sutra procedures are outpatient visits where you can return home the same day.', 9),
    (N'Home', NULL, N'Are therapy prices transparent before starting treatment?', N'Yes. Every therapy lists its per-sitting price clearly (ranging from ₹400 to ₹4,000 depending on the procedure), and you receive an itemized plan before beginning.', 10),
    (N'Home', NULL, N'How long does a typical therapy sitting take?', N'Most individual sessions such as Abhyanga, Shirodhara, or Kati Basti take between 30 and 60 minutes, while full Vamana/Virechana detox courses span 7–10 days.', 11),
    (N'Home', NULL, N'Should I eat before coming for Abhyanga or Swedana?', N'It is best to arrive either on a light stomach or at least 1.5–2 hours after a light meal for oil and steam therapies.', 12),
    (N'Home', NULL, N'Can I take Ayurvedic treatment along with my ongoing diabetes or thyroid medicine?', N'Yes. Our doctors review your existing medications and advise safe Ayurvedic support without abruptly stopping essential modern medicines.', 13),
    (N'Home', NULL, N'Do you provide separate male and female Panchakarma therapists?', N'Yes, trained male and female Panchakarma technicians are available so every patient feels comfortable and respected.', 14),
    (N'Home', NULL, N'Are Ayurvedic formulations safe for elderly patients and children?', N'Doses and therapies are gently adjusted based on age, digestive strength (Agni), and medical condition under direct physician supervision.', 15),
    (N'Home', NULL, N'Can pregnant women undergo Panchakarma?', N'Intensive detox procedures are avoided during pregnancy. Only gentle doctor-approved prenatal comfort measures or nutrition advice are offered when appropriate.', 16),
    (N'Home', NULL, N'How many sittings are usually required for knee pain or back pain?', N'Depending on severity and duration, doctors typically recommend an initial 7 to 14 sitting course of Janu Basti or Kati Basti paired with internal herbs.', 17),
    (N'Home', NULL, N'What should I do after finishing a Panchakarma session?', N'After warm oil or steam therapy, avoid cold drafts, cold drinks, and heavy fried food for the rest of the day, and take warm water and rest.', 18),
    (N'Home', NULL, N'How do follow-ups work after starting treatment?', N'Our care team schedules periodic reviews (in-clinic or via phone/WhatsApp) to track symptom improvement, adjust dosages, and update your diet plan.', 19),
    (N'Home', NULL, N'What are your clinic hours and days open?', N'The clinic is open daily from 9:00 am to 7:00 pm. Calling ahead helps reserve your preferred therapy room slot without waiting.', 20);
END
GO
