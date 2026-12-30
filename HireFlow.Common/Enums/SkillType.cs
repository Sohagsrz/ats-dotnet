using HireFlow.Common.DTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;

namespace HireFlow.Common.Enums
{
    public enum SkillType
    {
        // ============================================================
        // Programming & Technical (IDs 1..6 preserved for seeded rows)
        // ============================================================
        [Display(Name = "C#", GroupName = "Programming")]
        CSharp = 1,

        [Display(Name = "ASP.NET Core", GroupName = "Programming")]
        AspNetCore = 2,

        [Display(Name = "SQL Server", GroupName = "Programming")]
        SqlServer = 3,

        [Display(Name = "Entity Framework Core", GroupName = "Programming")]
        EntityFrameworkCore = 4,

        [Display(Name = "JavaScript", GroupName = "Programming")]
        JavaScript = 5,

        [Display(Name = "React", GroupName = "Programming")]
        React = 6,

        [Display(Name = "TypeScript", GroupName = "Programming")]
        TypeScript = 7,

        [Display(Name = "Python", GroupName = "Programming")]
        Python = 8,

        [Display(Name = "Java", GroupName = "Programming")]
        Java = 9,

        [Display(Name = "Go", GroupName = "Programming")]
        Go = 10,

        [Display(Name = "Rust", GroupName = "Programming")]
        Rust = 11,

        [Display(Name = "C++", GroupName = "Programming")]
        Cpp = 12,

        [Display(Name = "C", GroupName = "Programming")]
        CLang = 13,

        [Display(Name = "PHP", GroupName = "Programming")]
        Php = 14,

        [Display(Name = "Ruby", GroupName = "Programming")]
        Ruby = 15,

        [Display(Name = "Swift", GroupName = "Programming")]
        Swift = 16,

        [Display(Name = "Kotlin", GroupName = "Programming")]
        Kotlin = 17,

        [Display(Name = "Dart", GroupName = "Programming")]
        Dart = 18,

        [Display(Name = "Scala", GroupName = "Programming")]
        Scala = 19,

        [Display(Name = "R", GroupName = "Programming")]
        RLang = 20,

        [Display(Name = "Bash / Shell Scripting", GroupName = "Programming")]
        BashScripting = 21,

        [Display(Name = "PowerShell", GroupName = "Programming")]
        PowerShell = 22,

        [Display(Name = "HTML5", GroupName = "Programming")]
        Html5 = 23,

        [Display(Name = "CSS3", GroupName = "Programming")]
        Css3 = 24,

        [Display(Name = "Tailwind CSS", GroupName = "Programming")]
        TailwindCss = 25,

        [Display(Name = "Bootstrap", GroupName = "Programming")]
        Bootstrap = 26,

        [Display(Name = "Sass / SCSS", GroupName = "Programming")]
        Sass = 27,

        [Display(Name = "Next.js", GroupName = "Programming")]
        NextJs = 28,

        [Display(Name = "Angular", GroupName = "Programming")]
        Angular = 29,

        [Display(Name = "Vue.js", GroupName = "Programming")]
        VueJs = 30,

        [Display(Name = "Nuxt.js", GroupName = "Programming")]
        NuxtJs = 31,

        [Display(Name = "Svelte", GroupName = "Programming")]
        Svelte = 32,

        [Display(Name = "Redux", GroupName = "Programming")]
        Redux = 33,

        [Display(Name = "Blazor", GroupName = "Programming")]
        Blazor = 34,

        [Display(Name = "Razor Pages", GroupName = "Programming")]
        RazorPages = 35,

        [Display(Name = ".NET MAUI", GroupName = "Programming")]
        DotNetMaui = 36,

        [Display(Name = "WPF", GroupName = "Programming")]
        Wpf = 37,

        [Display(Name = "Node.js", GroupName = "Programming")]
        NodeJs = 38,

        [Display(Name = "Express.js", GroupName = "Programming")]
        ExpressJs = 39,

        [Display(Name = "NestJS", GroupName = "Programming")]
        NestJs = 40,

        [Display(Name = "Spring Boot", GroupName = "Programming")]
        SpringBoot = 41,

        [Display(Name = "Hibernate", GroupName = "Programming")]
        Hibernate = 42,

        [Display(Name = "Django", GroupName = "Programming")]
        Django = 43,

        [Display(Name = "Flask", GroupName = "Programming")]
        Flask = 44,

        [Display(Name = "FastAPI", GroupName = "Programming")]
        FastApi = 45,

        [Display(Name = "Laravel", GroupName = "Programming")]
        Laravel = 46,

        [Display(Name = "Ruby on Rails", GroupName = "Programming")]
        RubyOnRails = 47,

        [Display(Name = "Flutter", GroupName = "Programming")]
        Flutter = 48,

        [Display(Name = "React Native", GroupName = "Programming")]
        ReactNative = 49,

        [Display(Name = "Android SDK", GroupName = "Programming")]
        AndroidSdk = 50,

        [Display(Name = "SwiftUI", GroupName = "Programming")]
        SwiftUi = 51,

        [Display(Name = "PostgreSQL", GroupName = "Programming")]
        PostgreSql = 52,

        [Display(Name = "MySQL", GroupName = "Programming")]
        MySql = 53,

        [Display(Name = "MariaDB", GroupName = "Programming")]
        MariaDb = 54,

        [Display(Name = "Oracle Database", GroupName = "Programming")]
        OracleDatabase = 55,

        [Display(Name = "SQLite", GroupName = "Programming")]
        Sqlite = 56,

        [Display(Name = "MongoDB", GroupName = "Programming")]
        MongoDb = 57,

        [Display(Name = "Redis", GroupName = "Programming")]
        Redis = 58,

        [Display(Name = "Elasticsearch", GroupName = "Programming")]
        Elasticsearch = 59,

        [Display(Name = "Cassandra", GroupName = "Programming")]
        Cassandra = 60,

        [Display(Name = "DynamoDB", GroupName = "Programming")]
        DynamoDb = 61,

        [Display(Name = "Firebase", GroupName = "Programming")]
        Firebase = 62,

        [Display(Name = "Supabase", GroupName = "Programming")]
        Supabase = 63,

        [Display(Name = "RESTful APIs", GroupName = "Programming")]
        RestfulApis = 64,

        [Display(Name = "GraphQL", GroupName = "Programming")]
        GraphQl = 65,

        [Display(Name = "gRPC", GroupName = "Programming")]
        Grpc = 66,

        [Display(Name = "WebSockets", GroupName = "Programming")]
        WebSockets = 67,

        [Display(Name = "SignalR", GroupName = "Programming")]
        SignalR = 68,

        [Display(Name = "Microservices", GroupName = "Programming")]
        Microservices = 69,

        [Display(Name = "Clean Architecture", GroupName = "Programming")]
        CleanArchitecture = 70,

        [Display(Name = "Domain-Driven Design", GroupName = "Programming")]
        DomainDrivenDesign = 71,

        [Display(Name = "Event-Driven Architecture", GroupName = "Programming")]
        EventDrivenArchitecture = 72,

        [Display(Name = "System Design", GroupName = "Programming")]
        SystemDesign = 73,

        [Display(Name = "Design Patterns", GroupName = "Programming")]
        DesignPatterns = 74,

        [Display(Name = "SOLID Principles", GroupName = "Programming")]
        SolidPrinciples = 75,

        [Display(Name = "LINQ", GroupName = "Programming")]
        Linq = 76,

        [Display(Name = "AutoMapper", GroupName = "Programming")]
        AutoMapper = 77,

        [Display(Name = "Docker", GroupName = "Programming")]
        Docker = 78,

        [Display(Name = "Kubernetes", GroupName = "Programming")]
        Kubernetes = 79,

        [Display(Name = "Helm", GroupName = "Programming")]
        Helm = 80,

        [Display(Name = "AWS", GroupName = "Programming")]
        Aws = 81,

        [Display(Name = "Microsoft Azure", GroupName = "Programming")]
        Azure = 82,

        [Display(Name = "Google Cloud Platform", GroupName = "Programming")]
        GoogleCloudPlatform = 83,

        [Display(Name = "Terraform", GroupName = "Programming")]
        Terraform = 84,

        [Display(Name = "Ansible", GroupName = "Programming")]
        Ansible = 85,

        [Display(Name = "Jenkins", GroupName = "Programming")]
        Jenkins = 86,

        [Display(Name = "GitHub Actions", GroupName = "Programming")]
        GitHubActions = 87,

        [Display(Name = "GitLab CI/CD", GroupName = "Programming")]
        GitLabCiCd = 88,

        [Display(Name = "Azure DevOps", GroupName = "Programming")]
        AzureDevOps = 89,

        [Display(Name = "Nginx", GroupName = "Programming")]
        Nginx = 90,

        [Display(Name = "Linux Administration", GroupName = "Programming")]
        LinuxAdministration = 91,

        [Display(Name = "Git", GroupName = "Programming")]
        Git = 92,

        [Display(Name = "RabbitMQ", GroupName = "Programming")]
        RabbitMq = 93,

        [Display(Name = "Apache Kafka", GroupName = "Programming")]
        ApacheKafka = 94,

        [Display(Name = "Hangfire", GroupName = "Programming")]
        Hangfire = 95,

        [Display(Name = "Unit Testing", GroupName = "Programming")]
        UnitTesting = 96,

        [Display(Name = "Integration Testing", GroupName = "Programming")]
        IntegrationTesting = 97,

        [Display(Name = "xUnit", GroupName = "Programming")]
        XUnit = 98,

        [Display(Name = "NUnit", GroupName = "Programming")]
        NUnit = 99,

        [Display(Name = "Jest", GroupName = "Programming")]
        Jest = 100,

        [Display(Name = "Cypress", GroupName = "Programming")]
        Cypress = 101,

        [Display(Name = "Playwright", GroupName = "Programming")]
        Playwright = 102,

        [Display(Name = "Selenium", GroupName = "Programming")]
        Selenium = 103,

        [Display(Name = "Postman", GroupName = "Programming")]
        Postman = 104,

        [Display(Name = "Swagger / OpenAPI", GroupName = "Programming")]
        SwaggerOpenApi = 105,

        [Display(Name = "OAuth 2.0", GroupName = "Programming")]
        OAuth2 = 106,

        [Display(Name = "OpenID Connect", GroupName = "Programming")]
        OpenIdConnect = 107,

        [Display(Name = "JWT Authentication", GroupName = "Programming")]
        JwtAuthentication = 108,

        [Display(Name = "OWASP Security", GroupName = "Programming")]
        OwaspSecurity = 109,

        [Display(Name = "Penetration Testing", GroupName = "Programming")]
        PenetrationTesting = 110,

        [Display(Name = "Machine Learning", GroupName = "Programming")]
        MachineLearning = 111,

        [Display(Name = "Deep Learning", GroupName = "Programming")]
        DeepLearning = 112,

        [Display(Name = "PyTorch", GroupName = "Programming")]
        PyTorch = 113,

        [Display(Name = "TensorFlow", GroupName = "Programming")]
        TensorFlow = 114,

        [Display(Name = "Scikit-learn", GroupName = "Programming")]
        ScikitLearn = 115,

        [Display(Name = "Pandas", GroupName = "Programming")]
        Pandas = 116,

        [Display(Name = "NumPy", GroupName = "Programming")]
        NumPy = 117,

        [Display(Name = "Apache Spark", GroupName = "Programming")]
        ApacheSpark = 118,

        [Display(Name = "Data Engineering", GroupName = "Programming")]
        DataEngineering = 119,

        [Display(Name = "ETL Pipelines", GroupName = "Programming")]
        EtlPipelines = 120,

        [Display(Name = "LLM Integration", GroupName = "Programming")]
        LlmIntegration = 121,

        [Display(Name = "RAG Architecture", GroupName = "Programming")]
        RagArchitecture = 122,

        [Display(Name = "Prompt Engineering", GroupName = "Programming")]
        PromptEngineering = 123,

        [Display(Name = "Computer Vision", GroupName = "Programming")]
        ComputerVision = 124,

        [Display(Name = "Natural Language Processing", GroupName = "Programming")]
        NaturalLanguageProcessing = 125,

        // ============================================================
        // Business & Domain (IDs 126..185)
        // ============================================================
        [Display(Name = "Product Management", GroupName = "Business")]
        ProductManagement = 126,

        [Display(Name = "Project Management", GroupName = "Business")]
        ProjectManagement = 127,

        [Display(Name = "Program Management", GroupName = "Business")]
        ProgramManagement = 128,

        [Display(Name = "Agile Methodology", GroupName = "Business")]
        AgileMethodology = 129,

        [Display(Name = "Scrum", GroupName = "Business")]
        Scrum = 130,

        [Display(Name = "Kanban", GroupName = "Business")]
        Kanban = 131,

        [Display(Name = "Business Analysis", GroupName = "Business")]
        BusinessAnalysis = 132,

        [Display(Name = "Requirements Gathering", GroupName = "Business")]
        RequirementsGathering = 133,

        [Display(Name = "User Story Mapping", GroupName = "Business")]
        UserStoryMapping = 134,

        [Display(Name = "Product Strategy", GroupName = "Business")]
        ProductStrategy = 135,

        [Display(Name = "Product Roadmapping", GroupName = "Business")]
        ProductRoadmapping = 136,

        [Display(Name = "Go-To-Market Strategy", GroupName = "Business")]
        GoToMarketStrategy = 137,

        [Display(Name = "Backlog Prioritization", GroupName = "Business")]
        BacklogPrioritization = 138,

        [Display(Name = "Stakeholder Management", GroupName = "Business")]
        StakeholderManagement = 139,

        [Display(Name = "Business Process Improvement", GroupName = "Business")]
        BusinessProcessImprovement = 140,

        [Display(Name = "Business Intelligence", GroupName = "Business")]
        BusinessIntelligence = 141,

        [Display(Name = "Power BI", GroupName = "Business")]
        PowerBi = 142,

        [Display(Name = "Tableau", GroupName = "Business")]
        Tableau = 143,

        [Display(Name = "Looker", GroupName = "Business")]
        Looker = 144,

        [Display(Name = "Advanced Excel", GroupName = "Business")]
        AdvancedExcel = 145,

        [Display(Name = "Financial Analysis", GroupName = "Business")]
        FinancialAnalysis = 146,

        [Display(Name = "Financial Modeling", GroupName = "Business")]
        FinancialModeling = 147,

        [Display(Name = "Budgeting & Forecasting", GroupName = "Business")]
        BudgetingForecasting = 148,

        [Display(Name = "Cost-Benefit Analysis", GroupName = "Business")]
        CostBenefitAnalysis = 149,

        [Display(Name = "Risk Management", GroupName = "Business")]
        RiskManagement = 150,

        [Display(Name = "Regulatory Compliance", GroupName = "Business")]
        RegulatoryCompliance = 151,

        [Display(Name = "Data Analysis", GroupName = "Business")]
        DataAnalysis = 152,

        [Display(Name = "Market Research", GroupName = "Business")]
        MarketResearch = 153,

        [Display(Name = "Competitive Analysis", GroupName = "Business")]
        CompetitiveAnalysis = 154,

        [Display(Name = "Customer Segmentation", GroupName = "Business")]
        CustomerSegmentation = 155,

        [Display(Name = "Digital Marketing", GroupName = "Business")]
        DigitalMarketing = 156,

        [Display(Name = "SEO / SEM", GroupName = "Business")]
        SeoSem = 157,

        [Display(Name = "Google Analytics", GroupName = "Business")]
        GoogleAnalytics = 158,

        [Display(Name = "Performance Marketing", GroupName = "Business")]
        PerformanceMarketing = 159,

        [Display(Name = "Content Strategy", GroupName = "Business")]
        ContentStrategy = 160,

        [Display(Name = "Product Marketing", GroupName = "Business")]
        ProductMarketing = 161,

        [Display(Name = "Brand Management", GroupName = "Business")]
        BrandManagement = 162,

        [Display(Name = "Copywriting", GroupName = "Business")]
        Copywriting = 163,

        [Display(Name = "Sales Strategy", GroupName = "Business")]
        SalesStrategy = 164,

        [Display(Name = "B2B Sales", GroupName = "Business")]
        B2bSales = 165,

        [Display(Name = "Enterprise Sales", GroupName = "Business")]
        EnterpriseSales = 166,

        [Display(Name = "Lead Generation", GroupName = "Business")]
        LeadGeneration = 167,

        [Display(Name = "Account Management", GroupName = "Business")]
        AccountManagement = 168,

        [Display(Name = "Customer Success", GroupName = "Business")]
        CustomerSuccess = 169,

        [Display(Name = "Client Onboarding", GroupName = "Business")]
        ClientOnboarding = 170,

        [Display(Name = "CRM Administration", GroupName = "Business")]
        CrmAdministration = 171,

        [Display(Name = "Salesforce", GroupName = "Business")]
        Salesforce = 172,

        [Display(Name = "HubSpot", GroupName = "Business")]
        HubSpot = 173,

        [Display(Name = "ERP Systems", GroupName = "Business")]
        ErpSystems = 174,

        [Display(Name = "SAP", GroupName = "Business")]
        Sap = 175,

        [Display(Name = "Supply Chain Management", GroupName = "Business")]
        SupplyChainManagement = 176,

        [Display(Name = "Procurement & Vendor Management", GroupName = "Business")]
        ProcurementVendorManagement = 177,

        [Display(Name = "Operations Management", GroupName = "Business")]
        OperationsManagement = 178,

        [Display(Name = "Lean Six Sigma", GroupName = "Business")]
        LeanSixSigma = 179,

        [Display(Name = "Quality Assurance Management", GroupName = "Business")]
        QualityAssuranceManagement = 180,

        [Display(Name = "Change Management", GroupName = "Business")]
        ChangeManagement = 181,

        [Display(Name = "Strategic Planning", GroupName = "Business")]
        StrategicPlanning = 182,

        [Display(Name = "OKR & KPI Tracking", GroupName = "Business")]
        OkrKpiTracking = 183,

        [Display(Name = "Contract Management", GroupName = "Business")]
        ContractManagement = 184,

        [Display(Name = "UX Research", GroupName = "Business")]
        UxResearch = 185,

        [Display(Name = "Wireframing & Prototyping", GroupName = "Business")]
        WireframingPrototyping = 186,

        [Display(Name = "Figma", GroupName = "Business")]
        Figma = 187,

        [Display(Name = "Technical Writing", GroupName = "Business")]
        TechnicalWriting = 188,

        // ============================================================
        // Soft Skills (IDs 189..238)
        // ============================================================
        [Display(Name = "Verbal Communication", GroupName = "Soft Skills")]
        VerbalCommunication = 189,

        [Display(Name = "Written Communication", GroupName = "Soft Skills")]
        WrittenCommunication = 190,

        [Display(Name = "Active Listening", GroupName = "Soft Skills")]
        ActiveListening = 191,

        [Display(Name = "Public Speaking", GroupName = "Soft Skills")]
        PublicSpeaking = 192,

        [Display(Name = "Executive Presentation", GroupName = "Soft Skills")]
        ExecutivePresentation = 193,

        [Display(Name = "Storytelling with Data", GroupName = "Soft Skills")]
        StorytellingWithData = 194,

        [Display(Name = "Team Leadership", GroupName = "Soft Skills")]
        TeamLeadership = 195,

        [Display(Name = "People Management", GroupName = "Soft Skills")]
        PeopleManagement = 196,

        [Display(Name = "Servant Leadership", GroupName = "Soft Skills")]
        ServantLeadership = 197,

        [Display(Name = "Mentoring", GroupName = "Soft Skills")]
        Mentoring = 198,

        [Display(Name = "Coaching", GroupName = "Soft Skills")]
        Coaching = 199,

        [Display(Name = "Delegation", GroupName = "Soft Skills")]
        Delegation = 200,

        [Display(Name = "Cross-Functional Collaboration", GroupName = "Soft Skills")]
        CrossFunctionalCollaboration = 201,

        [Display(Name = "Teamwork", GroupName = "Soft Skills")]
        Teamwork = 202,

        [Display(Name = "Remote Collaboration", GroupName = "Soft Skills")]
        RemoteCollaboration = 203,

        [Display(Name = "Problem Solving", GroupName = "Soft Skills")]
        ProblemSolving = 204,

        [Display(Name = "Critical Thinking", GroupName = "Soft Skills")]
        CriticalThinking = 205,

        [Display(Name = "Analytical Thinking", GroupName = "Soft Skills")]
        AnalyticalThinking = 206,

        [Display(Name = "Structured Thinking", GroupName = "Soft Skills")]
        StructuredThinking = 207,

        [Display(Name = "Root Cause Analysis", GroupName = "Soft Skills")]
        RootCauseAnalysis = 208,

        [Display(Name = "Decision Making", GroupName = "Soft Skills")]
        DecisionMaking = 209,

        [Display(Name = "Judgment Under Pressure", GroupName = "Soft Skills")]
        JudgmentUnderPressure = 210,

        [Display(Name = "Adaptability", GroupName = "Soft Skills")]
        Adaptability = 211,

        [Display(Name = "Resilience", GroupName = "Soft Skills")]
        Resilience = 212,

        [Display(Name = "Learning Agility", GroupName = "Soft Skills")]
        LearningAgility = 213,

        [Display(Name = "Time Management", GroupName = "Soft Skills")]
        TimeManagement = 214,

        [Display(Name = "Task Prioritization", GroupName = "Soft Skills")]
        TaskPrioritization = 215,

        [Display(Name = "Goal Setting", GroupName = "Soft Skills")]
        GoalSetting = 216,

        [Display(Name = "Organization Skills", GroupName = "Soft Skills")]
        OrganizationSkills = 217,

        [Display(Name = "Attention to Detail", GroupName = "Soft Skills")]
        AttentionToDetail = 218,

        [Display(Name = "Ownership & Accountability", GroupName = "Soft Skills")]
        OwnershipAccountability = 219,

        [Display(Name = "Initiative & Proactiveness", GroupName = "Soft Skills")]
        InitiativeProactiveness = 220,

        [Display(Name = "Self-Motivation", GroupName = "Soft Skills")]
        SelfMotivation = 221,

        [Display(Name = "Work Ethic", GroupName = "Soft Skills")]
        WorkEthic = 222,

        [Display(Name = "Conflict Resolution", GroupName = "Soft Skills")]
        ConflictResolution = 223,

        [Display(Name = "Mediation", GroupName = "Soft Skills")]
        Mediation = 224,

        [Display(Name = "Negotiation", GroupName = "Soft Skills")]
        Negotiation = 225,

        [Display(Name = "Persuasion & Influence", GroupName = "Soft Skills")]
        PersuasionInfluence = 226,

        [Display(Name = "Consensus Building", GroupName = "Soft Skills")]
        ConsensusBuilding = 227,

        [Display(Name = "Emotional Intelligence", GroupName = "Soft Skills")]
        EmotionalIntelligence = 228,

        [Display(Name = "Empathy", GroupName = "Soft Skills")]
        Empathy = 229,

        [Display(Name = "Cultural Competence", GroupName = "Soft Skills")]
        CulturalCompetence = 230,

        [Display(Name = "Customer Empathy", GroupName = "Soft Skills")]
        CustomerEmpathy = 231,

        [Display(Name = "Client Relationship Building", GroupName = "Soft Skills")]
        ClientRelationshipBuilding = 232,

        [Display(Name = "Constructive Feedback", GroupName = "Soft Skills")]
        ConstructiveFeedback = 233,

        [Display(Name = "Receiving Feedback", GroupName = "Soft Skills")]
        ReceivingFeedback = 234,

        [Display(Name = "Stress Management", GroupName = "Soft Skills")]
        StressManagement = 235,

        [Display(Name = "Creative Thinking", GroupName = "Soft Skills")]
        CreativeThinking = 236,

        [Display(Name = "Brainstorming & Facilitation", GroupName = "Soft Skills")]
        BrainstormingFacilitation = 237,

        [Display(Name = "Workshop Facilitation", GroupName = "Soft Skills")]
        WorkshopFacilitation = 238
    }

    public static class SkillCatalog
    {
        private static readonly List<SkillReadDTO> AllSkills = BuildCatalog();
        private static readonly Dictionary<int, SkillReadDTO> ById = AllSkills.ToDictionary(s => s.Id);
        private static readonly Dictionary<int, string> NameById = AllSkills.ToDictionary(s => s.Id, s => s.Name);

        public static List<SkillReadDTO> GetAll() => AllSkills.ToList();

        public static SkillReadDTO? GetById(int id) => ById.TryGetValue(id, out var skill) ? skill : null;

        public static IReadOnlyDictionary<int, string> GetNameMap() => NameById;

        private static List<SkillReadDTO> BuildCatalog()
        {
            var type = typeof(SkillType);
            var list = new List<SkillReadDTO>();

            foreach (var value in Enum.GetValues<SkillType>())
            {
                var member = type.GetMember(value.ToString()).FirstOrDefault();
                var display = member?.GetCustomAttribute<DisplayAttribute>();

                list.Add(new SkillReadDTO
                {
                    Id = (int)value,
                    Name = display?.Name ?? value.ToString(),
                    Category = display?.GroupName ?? "General"
                });
            }

            return list;
        }
    }
}
