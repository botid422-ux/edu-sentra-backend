namespace SchoolManagement.Modules.v1.Academic.Models.Enums
{
    public class AcademicSubjects
    {
        public static Dictionary<int, List<string>> subjects = new Dictionary<int, List<string>>
        {
            // 🧒 Pre-primary (learning areas)
            { 1, new List<string> { "Basic Activities", "Rhymes", "Drawing", "Story Telling", "Play Learning" } },

            { 2, new List<string> { "English", "Nepali", "Mathematics", "Drawing", "Rhymes", "General Knowledge" } },

            // 📘 Primary (Class 1–5)
            { 3, new List<string> { "English", "Nepali", "Mathematics", "Science and Technology", "Social Studies and Human Values", "Creative Arts" } },

            { 4, new List<string> { "English", "Nepali", "Mathematics", "Science and Technology", "Social Studies and Human Values", "Computer", "Creative Arts" } },

            { 5, new List<string> { "English", "Nepali", "Mathematics", "Science and Technology", "Social Studies and Human Values", "Health and Physical Education" } },

            { 6, new List<string> { "English", "Nepali", "Mathematics", "Science and Technology", "Social Studies and Human Values", "Computer Science" } },

            // 📗 Lower Secondary (Class 6–8)
            { 7, new List<string> { "English", "Nepali", "Mathematics", "Science and Technology", "Social Studies", "Computer Science", "Health and Physical Education" } },

            { 8, new List<string> { "English", "Nepali", "Mathematics", "Science and Technology", "Social Studies", "Computer Science", "Optional Mathematics" } },

            { 9, new List<string> { "English", "Nepali", "Mathematics", "Science and Technology", "Social Studies", "Computer Science", "Optional Mathematics" } },

            { 10, new List<string> { "English", "Nepali", "Mathematics", "Science and Technology", "Social Studies", "Computer Science", "Optional Mathematics" } },

            { 11, new List<string> { "English", "Nepali", "Mathematics", "Science and Technology", "Social Studies", "Computer Science", "Optional Mathematics" } },

            { 12, new List<string> { "English", "Nepali", "Mathematics", "Science and Technology", "Social Studies", "Computer Science", "Optional Mathematics" } },


            // 🎯 Secondary (SEE Class 9–10)
            { 13, new List<string>
                {
                    "English",
                    "Nepali",
                    "Mathematics",
                    "Science and Technology",
                    "Social Studies",
                    "Health and Physical Education",
                    "Optional Mathematics",
                    "Computer Science"
                }
            },

            { 14, new List<string>
                {
                    "English",
                    "Nepali",
                    "Mathematics",
                    "Science and Technology",
                    "Social Studies",
                    "Health and Physical Education",
                    "Optional Mathematics",
                    "Computer Science"
                }
            },


            // 🎓 Class 11–12 (STREAM + OPTIONAL BASED)
            { 15, new List<string>
                {
                    // Compulsory
                    "English",
                    "Nepali",
                    "Social Studies",

                    // Science Stream
                    "Physics",
                    "Chemistry",
                    "Biology",
                    "Mathematics",
                    "Computer Science",

                    // Management Stream
                    "Accountancy",
                    "Economics",
                    "Business Studies",

                    // Humanities
                    "History",
                    "Geography",
                    "Political Science",
                    "Sociology",
                    "Psychology",

                    // Technical (CDC-based)
                    "Agriculture",
                    "Veterinary Science",
                    "Engineering Drawing",
                    "Computer Application"
                }
            },

            { 16, new List<string>
                {
                    // Same as Class 11
                    "English",
                    "Nepali",
                    "Social Studies",

                    "Physics",
                    "Chemistry",
                    "Biology",
                    "Mathematics",
                    "Computer Science",

                    "Accountancy",
                    "Economics",
                    "Business Studies",

                    "History",
                    "Geography",
                    "Political Science",
                    "Sociology",
                    "Psychology",

                    "Agriculture",
                    "Veterinary Science",
                    "Engineering Drawing",
                    "Computer Application"
                }
            }
        };
    }
}