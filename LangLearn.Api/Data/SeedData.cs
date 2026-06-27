using LangLearn.Api.Data;
using LangLearn.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LangLearn.Api.Data;

public static class SeedData
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Users.AnyAsync()) return;

        var admin = new User
        {
            Username = "admin",
            Email = "admin@example.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
            IsAdmin = true
        };
        var user1 = new User
        {
            Username = "alex",
            Email = "alex@example.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456")
        };
        var user2 = new User
        {
            Username = "maria",
            Email = "maria@example.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456")
        };
        db.Users.AddRange(admin, user1, user2);
        await db.SaveChangesAsync();

        var engBeginner = new Course
        {
            Title = "English for Beginners",
            Description = "Start your English journey from zero. Learn basic vocabulary, simple grammar, and everyday phrases. Perfect for absolute beginners.",
            Level = ProficiencyLevel.A1,
            LanguageId = 1,
            OrderIndex = 1,
            ImageUrl = "https://images.unsplash.com/photo-1546410531-bb4caa6b424d?w=600",
            Lessons = new List<Lesson>
            {
                new Lesson
                {
                    Title = "Greetings & Introductions",
                    Description = "Learn how to say hello, introduce yourself, and be polite in English.",
                    Type = LessonType.Flashcards,
                    DurationMinutes = 15,
                    OrderIndex = 1,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "Hello", Translation = "Привет", ExampleSentence = "Hello, how are you?", ExampleTranslation = "Привет, как дела?", Phonetic = "heh-LOH" },
                        new WordCard { Word = "Goodbye", Translation = "До свидания", ExampleSentence = "Goodbye, see you tomorrow!", ExampleTranslation = "До свидания, увидимся завтра!", Phonetic = "good-BY" },
                        new WordCard { Word = "Please", Translation = "Пожалуйста", ExampleSentence = "Please, sit down.", ExampleTranslation = "Пожалуйста, садитесь.", Phonetic = "pleez" },
                        new WordCard { Word = "Thank you", Translation = "Спасибо", ExampleSentence = "Thank you very much!", ExampleTranslation = "Большое спасибо!", Phonetic = "thank-yoo" },
                        new WordCard { Word = "My name is...", Translation = "Меня зовут...", ExampleSentence = "My name is Alex.", ExampleTranslation = "Меня зовут Алекс.", Phonetic = "my neym iz" },
                        new WordCard { Word = "Nice to meet you", Translation = "Приятно познакомиться", ExampleSentence = "Nice to meet you too!", ExampleTranslation = "Мне тоже приятно!", Phonetic = "nays t meet yoo" },
                        new WordCard { Word = "How are you?", Translation = "Как дела?", ExampleSentence = "Hi! How are you today?", ExampleTranslation = "Привет! Как дела сегодня?", Phonetic = "how ar yoo" },
                        new WordCard { Word = "I'm fine", Translation = "У меня всё хорошо", ExampleSentence = "I'm fine, thank you.", ExampleTranslation = "У меня всё хорошо, спасибо.", Phonetic = "aym fayn" },
                        new WordCard { Word = "Excuse me", Translation = "Извините", ExampleSentence = "Excuse me, where is the exit?", ExampleTranslation = "Извините, где выход?", Phonetic = "ik-skyooz mee" },
                        new WordCard { Word = "You're welcome", Translation = "Пожалуйста (не за что)", ExampleSentence = "You're welcome, have a nice day!", ExampleTranslation = "Не за что, хорошего дня!", Phonetic = "yoor wel-kum" }
                    }
                },
                new Lesson
                {
                    Title = "Numbers 1-20",
                    Description = "Learn to count in English from 1 to 20.",
                    Type = LessonType.Flashcards,
                    DurationMinutes = 10,
                    OrderIndex = 2,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "One", Translation = "Один", Phonetic = "wun" },
                        new WordCard { Word = "Two", Translation = "Два", Phonetic = "too" },
                        new WordCard { Word = "Three", Translation = "Три", Phonetic = "three" },
                        new WordCard { Word = "Four", Translation = "Четыре", Phonetic = "for" },
                        new WordCard { Word = "Five", Translation = "Пять", Phonetic = "fayv" },
                        new WordCard { Word = "Six", Translation = "Шесть", Phonetic = "siks" },
                        new WordCard { Word = "Seven", Translation = "Семь", Phonetic = "se-ven" },
                        new WordCard { Word = "Eight", Translation = "Восемь", Phonetic = "eyt" },
                        new WordCard { Word = "Nine", Translation = "Девять", Phonetic = "nayn" },
                        new WordCard { Word = "Ten", Translation = "Десять", Phonetic = "ten" },
                        new WordCard { Word = "Eleven", Translation = "Одиннадцать", Phonetic = "ih-LEH-ven" },
                        new WordCard { Word = "Twelve", Translation = "Двенадцать", Phonetic = "twelv" },
                        new WordCard { Word = "Thirteen", Translation = "Тринадцать", Phonetic = "thir-TEEN" },
                        new WordCard { Word = "Fourteen", Translation = "Четырнадцать", Phonetic = "for-TEEN" },
                        new WordCard { Word = "Fifteen", Translation = "Пятнадцать", Phonetic = "fif-TEEN" },
                        new WordCard { Word = "Sixteen", Translation = "Шестнадцать", Phonetic = "siks-TEEN" },
                        new WordCard { Word = "Seventeen", Translation = "Семнадцать", Phonetic = "seh-ven-TEEN" },
                        new WordCard { Word = "Eighteen", Translation = "Восемнадцать", Phonetic = "ay-TEEN" },
                        new WordCard { Word = "Nineteen", Translation = "Девятнадцать", Phonetic = "nayn-TEEN" },
                        new WordCard { Word = "Twenty", Translation = "Двадцать", Phonetic = "TWEN-tee" }
                    }
                },
                new Lesson
                {
                    Title = "Colors & Shapes",
                    Description = "Learn the names of common colors and basic shapes.",
                    Type = LessonType.Flashcards,
                    DurationMinutes = 12,
                    OrderIndex = 3,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "Red", Translation = "Красный", ExampleSentence = "The apple is red.", ExampleTranslation = "Яблоко красное.", Phonetic = "red" },
                        new WordCard { Word = "Blue", Translation = "Синий", ExampleSentence = "The sky is blue.", ExampleTranslation = "Небо синее.", Phonetic = "bloo" },
                        new WordCard { Word = "Green", Translation = "Зелёный", ExampleSentence = "The grass is green.", ExampleTranslation = "Трава зелёная.", Phonetic = "green" },
                        new WordCard { Word = "Yellow", Translation = "Жёлтый", ExampleSentence = "The sun is yellow.", ExampleTranslation = "Солнце жёлтое.", Phonetic = "yel-oh" },
                        new WordCard { Word = "Black", Translation = "Чёрный", ExampleSentence = "The cat is black.", ExampleTranslation = "Кошка чёрная.", Phonetic = "blak" },
                        new WordCard { Word = "White", Translation = "Белый", ExampleSentence = "The snow is white.", ExampleTranslation = "Снег белый.", Phonetic = "wayt" },
                        new WordCard { Word = "Circle", Translation = "Круг", ExampleSentence = "Draw a circle.", ExampleTranslation = "Нарисуй круг.", Phonetic = "SER-kul" },
                        new WordCard { Word = "Square", Translation = "Квадрат", ExampleSentence = "A square has four sides.", ExampleTranslation = "У квадрата четыре стороны.", Phonetic = "skwer" },
                        new WordCard { Word = "Triangle", Translation = "Треугольник", ExampleSentence = "A triangle has three sides.", ExampleTranslation = "У треугольника три стороны.", Phonetic = "TRY-ang-gul" }
                    }
                },
                new Lesson
                {
                    Title = "Family Members",
                    Description = "Learn words for family members in English.",
                    Type = LessonType.Flashcards,
                    DurationMinutes = 12,
                    OrderIndex = 4,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "Mother", Translation = "Мама", ExampleSentence = "My mother is a doctor.", ExampleTranslation = "Моя мама — врач.", Phonetic = "MUH-ther" },
                        new WordCard { Word = "Father", Translation = "Папа", ExampleSentence = "My father works in an office.", ExampleTranslation = "Мой папа работает в офисе.", Phonetic = "FAH-ther" },
                        new WordCard { Word = "Sister", Translation = "Сестра", ExampleSentence = "I have one sister.", ExampleTranslation = "У меня одна сестра.", Phonetic = "SIS-ter" },
                        new WordCard { Word = "Brother", Translation = "Брат", ExampleSentence = "My brother is younger than me.", ExampleTranslation = "Мой брат младше меня.", Phonetic = "BRUH-ther" },
                        new WordCard { Word = "Grandmother", Translation = "Бабушка", ExampleSentence = "My grandmother bakes amazing cakes.", ExampleTranslation = "Моя бабушка печёт потрясающие пироги.", Phonetic = "GRAND-muh-ther" },
                        new WordCard { Word = "Grandfather", Translation = "Дедушка", ExampleSentence = "My grandfather tells interesting stories.", ExampleTranslation = "Мой дедушка рассказывает интересные истории.", Phonetic = "GRAND-fah-ther" },
                        new WordCard { Word = "Son", Translation = "Сын", ExampleSentence = "Their son is five years old.", ExampleTranslation = "Их сын — пять лет.", Phonetic = "sun" },
                        new WordCard { Word = "Daughter", Translation = "Дочь", ExampleSentence = "She has a beautiful daughter.", ExampleTranslation = "У неё красивая дочь.", Phonetic = "DAW-ter" }
                    }
                },
                new Lesson
                {
                    Title = "Food & Drinks",
                    Description = "Essential food vocabulary for ordering and shopping.",
                    Type = LessonType.Flashcards,
                    DurationMinutes = 15,
                    OrderIndex = 5,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "Water", Translation = "Вода", ExampleSentence = "Can I have some water?", ExampleTranslation = "Можно мне воды?", Phonetic = "WAW-ter" },
                        new WordCard { Word = "Bread", Translation = "Хлеб", ExampleSentence = "I eat bread for breakfast.", ExampleTranslation = "Я ем хлеб на завтрак.", Phonetic = "bred" },
                        new WordCard { Word = "Milk", Translation = "Молоко", ExampleSentence = "Do you want milk in your coffee?", ExampleTranslation = "Хочешь молоко в кофе?", Phonetic = "milk" },
                        new WordCard { Word = "Apple", Translation = "Яблоко", ExampleSentence = "An apple a day keeps the doctor away.", ExampleTranslation = "Яблоко в день — и доктор не нужен.", Phonetic = "AP-pul" },
                        new WordCard { Word = "Chicken", Translation = "Курица", ExampleSentence = "I'd like grilled chicken.", ExampleTranslation = "Я бы хотел запечённую курицу.", Phonetic = "CHIK-en" },
                        new WordCard { Word = "Rice", Translation = "Рис", ExampleSentence = "We eat rice with vegetables.", ExampleTranslation = "Мы едим рис с овощами.", Phonetic = "rys" },
                        new WordCard { Word = "Coffee", Translation = "Кофе", ExampleSentence = "I drink coffee every morning.", ExampleTranslation = "Я пью кофе каждое утро.", Phonetic = "KOF-ee" },
                        new WordCard { Word = "Tea", Translation = "Чай", ExampleSentence = "Would you like some tea?", ExampleTranslation = "Хотите чаю?", Phonetic = "tee" },
                        new WordCard { Word = "Sugar", Translation = "Сахар", ExampleSentence = "One sugar, please.", ExampleTranslation = "Одну ложку сахара, пожалуйста.", Phonetic = "SHOO-ger" },
                        new WordCard { Word = "Egg", Translation = "Яйцо", ExampleSentence = "I had two eggs for breakfast.", ExampleTranslation = "Я съел два яйца на завтрак.", Phonetic = "eg" }
                    }
                },
                new Lesson
                {
                    Title = "Greetings & Basics Quiz",
                    Description = "Test your knowledge of basic English greetings and phrases.",
                    Type = LessonType.Quiz,
                    DurationMinutes = 10,
                    OrderIndex = 6,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "How do you say 'Привет' in English?", Translation = "Hello", ExampleSentence = null, ExampleTranslation = "'Hello' is the standard greeting used at any time of day.", Distractors = "Goodbye|Please|Thank you" },
                        new WordCard { Word = "What does 'Thank you' mean?", Translation = "Спасибо", ExampleSentence = null, ExampleTranslation = "'Thank you' is used to express gratitude.", Distractors = "Пожалуйста|Извините|До свидания" },
                        new WordCard { Word = "Choose the correct translation for 'Извините':", Translation = "Excuse me", ExampleSentence = null, ExampleTranslation = "'Excuse me' is used to get attention or apologize.", Distractors = "Hello|Goodbye|Please" },
                        new WordCard { Word = "What is 'До свидания' in English?", Translation = "Goodbye", ExampleSentence = null, ExampleTranslation = "'Goodbye' is used when parting from someone.", Distractors = "Hello|Thank you|Please" },
                        new WordCard { Word = "How do you ask 'Как дела?' in English?", Translation = "How are you?", ExampleSentence = null, ExampleTranslation = "'How are you?' is a common greeting asking about someone's well-being.", Distractors = "What is your name?|Where are you from?|How old are you?" }
                    }
                },
                new Lesson
                {
                    Title = "Everyday English Reading",
                    Description = "Practice reading simple English texts about daily life.",
                    Type = LessonType.Reading,
                    DurationMinutes = 15,
                    OrderIndex = 7,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "Morning Routine", Translation = "Утренняя рутина", ExampleSentence = "Every morning, I wake up at 7 o'clock. I brush my teeth and take a shower. Then I have breakfast with my family.", ExampleTranslation = "Key vocabulary: wake up (просыпаться), brush teeth (чистить зубы), shower (душ), breakfast (завтрак)" },
                        new WordCard { Word = "At School", Translation = "В школе", ExampleSentence = "I go to school by bus. My favorite subject is English. I have lunch at 12 o'clock in the cafeteria.", ExampleTranslation = "Key vocabulary: bus (автобус), subject (предмет), lunch (обед), cafeteria (столовая)" },
                        new WordCard { Word = "Going Shopping", Translation = "Шопинг", ExampleSentence = "I need to buy some bread and milk at the supermarket. The cashier says the total is five dollars.", ExampleTranslation = "Key vocabulary: buy (покупать), supermarket (супермаркет), cashier (кассир), total (итого)" },
                        new WordCard { Word = "Evening at Home", Translation = "Вечер дома", ExampleSentence = "In the evening, I watch TV and read a book. Before bed, I call my friend to say goodnight.", ExampleTranslation = "Key vocabulary: evening (вечер), watch TV (смотреть ТВ), bed (кровать), goodnight (спокойной ночи)" }
                    }
                }
            }
        };

        var engGrammar = new Course
        {
            Title = "English Grammar Essentials",
            Description = "Master the core grammar structures of English. Perfect for A2-B1 level learners who want to build a solid foundation.",
            Level = ProficiencyLevel.A2,
            LanguageId = 1,
            OrderIndex = 2,
            Lessons = new List<Lesson>
            {
                new Lesson
                {
                    Title = "Present Simple Tense",
                    Description = "Learn when and how to use Present Simple in English.",
                    Type = LessonType.Grammar,
                    DurationMinutes = 20,
                    OrderIndex = 1,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "I work", Translation = "Я работаю", ExampleSentence = "I work in an office.", ExampleTranslation = "Я работаю в офисе.", Phonetic = "ay wuhk" },
                        new WordCard { Word = "She reads", Translation = "Она читает", ExampleSentence = "She reads a book every day.", ExampleTranslation = "Она читает книгу каждый день.", Phonetic = "shee reedz" },
                        new WordCard { Word = "They play", Translation = "Они играют", ExampleSentence = "They play football on Sundays.", ExampleTranslation = "Они играют в футбол по воскресеньям.", Phonetic = "they play" },
                        new WordCard { Word = "Do you...?", Translation = "Ты...?", ExampleSentence = "Do you like coffee?", ExampleTranslation = "Тебе нравится кофе?", Phonetic = "doo yoo" },
                        new WordCard { Word = "He doesn't", Translation = "Он не", ExampleSentence = "He doesn't speak French.", ExampleTranslation = "Он не говорит по-французски.", Phonetic = "hee duh-znt" },
                        new WordCard { Word = "I don't", Translation = "Я не", ExampleSentence = "I don't understand.", ExampleTranslation = "Я не понимаю.", Phonetic = "ay dohnt" },
                        new WordCard { Word = "Does she...?", Translation = "Она...? (вопрос)", ExampleSentence = "Does she like music?", ExampleTranslation = "Ей нравится музыка?", Phonetic = "duhz shee" }
                    }
                },
                new Lesson
                {
                    Title = "Common Phrases for Travel",
                    Description = "Essential English phrases for traveling abroad.",
                    Type = LessonType.Reading,
                    DurationMinutes = 15,
                    OrderIndex = 2,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "Where is...?", Translation = "Где...?", ExampleSentence = "Where is the nearest hotel?", ExampleTranslation = "Где ближайший отель?", Phonetic = "wer iz" },
                        new WordCard { Word = "How much?", Translation = "Сколько стоит?", ExampleSentence = "How much does this cost?", ExampleTranslation = "Сколько это стоит?", Phonetic = "how much" },
                        new WordCard { Word = "I need help", Translation = "Мне нужна помощь", ExampleSentence = "I need help, please.", ExampleTranslation = "Мне нужна помощь, пожалуйста.", Phonetic = "ay need help" },
                        new WordCard { Word = "Excuse me", Translation = "Извините", ExampleSentence = "Excuse me, where is the bathroom?", ExampleTranslation = "Извините, где туалет?", Phonetic = "ik-skyooz mee" },
                        new WordCard { Word = "I don't understand", Translation = "Я не понимаю", ExampleSentence = "Sorry, I don't understand.", ExampleTranslation = "Извините, я не понимаю.", Phonetic = "ay dohnt un-der-stand" },
                        new WordCard { Word = "Can you help me?", Translation = "Вы можете мне помочь?", ExampleSentence = "Can you help me find my hotel?", ExampleTranslation = "Вы можете помочь мне найти мой отель?", Phonetic = "kan yoo help mee" },
                        new WordCard { Word = "What time is it?", Translation = "Который час?", ExampleSentence = "Excuse me, what time is it?", ExampleTranslation = "Извините, который час?", Phonetic = "wot taym iz it" },
                        new WordCard { Word = "I'm lost", Translation = "Я заблудился", ExampleSentence = "I'm lost. Can you show me on the map?", ExampleTranslation = "Я заблудился. Можете показать на карте?", Phonetic = "aym lost" }
                    }
                },
                new Lesson
                {
                    Title = "Past Simple Tense",
                    Description = "Learn to talk about completed actions in the past.",
                    Type = LessonType.Grammar,
                    DurationMinutes = 25,
                    OrderIndex = 3,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "I went", Translation = "Я пошёл", ExampleSentence = "I went to the store yesterday.", ExampleTranslation = "Я пошёл в магазин вчера.", Phonetic = "ay went" },
                        new WordCard { Word = "She saw", Translation = "Она увидела", ExampleSentence = "She saw a beautiful bird.", ExampleTranslation = "Она увидела красивую птицу.", Phonetic = "shee saw" },
                        new WordCard { Word = "We had", Translation = "У нас было", ExampleSentence = "We had a great time.", ExampleTranslation = "У нас было замечательное время.", Phonetic = "we had" },
                        new WordCard { Word = "Did you...?", Translation = "Ты...? (прошедшее)", ExampleSentence = "Did you go to school?", ExampleTranslation = "Ты ходил в школу?", Phonetic = "did yoo" },
                        new WordCard { Word = "I didn't", Translation = "Я не", ExampleSentence = "I didn't see anything.", ExampleTranslation = "Я ничего не видел.", Phonetic = "ay did-nt" },
                        new WordCard { Word = "He ate", Translation = "Он съел", ExampleSentence = "He ate breakfast at 8.", ExampleTranslation = "Он съел завтрак в 8.", Phonetic = "hee eyt" },
                        new WordCard { Word = "They were", Translation = "Они были", ExampleSentence = "They were at home.", ExampleTranslation = "Они были дома.", Phonetic = "they wur" }
                    }
                },
                new Lesson
                {
                    Title = "Grammar Quiz: Tenses",
                    Description = "Test your understanding of English tenses — Present Simple, Past Simple, and common phrases.",
                    Type = LessonType.Quiz,
                    DurationMinutes = 15,
                    OrderIndex = 4,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "Which is correct for a daily habit?", Translation = "I work in an office.", ExampleSentence = null, ExampleTranslation = "Present Simple is used for habits and routines.", Distractors = "I worked in an office.|I will work in an office.|I am working in an office." },
                        new WordCard { Word = "What tense: 'She read a book yesterday'?", Translation = "Past Simple", ExampleSentence = null, ExampleTranslation = "'Yesterday' signals Past Simple tense.", Distractors = "Present Simple|Future Simple|Present Continuous" },
                        new WordCard { Word = "Fill in: 'He ___ to school every day'", Translation = "goes", ExampleSentence = null, ExampleTranslation = "Third person singular in Present Simple adds -s/-es.", Distractors = "go|went|going|gone" },
                        new WordCard { Word = "What does 'Did you go?' ask about?", Translation = "A past action", ExampleSentence = null, ExampleTranslation = "'Did' + base verb = Past Simple question form.", Distractors = "A future action|A present habit|A current state" },
                        new WordCard { Word = "Which means 'Я не понимаю'?", Translation = "I don't understand", ExampleSentence = null, ExampleTranslation = "'Don't' + base verb = Present Simple negative.", Distractors = "I didn't understand|I won't understand|I haven't understood" },
                        new WordCard { Word = "Complete: 'They ___ football on Sundays'", Translation = "play", ExampleSentence = null, ExampleTranslation = "'On Sundays' indicates a regular activity → Present Simple.", Distractors = "plays|played|playing|will play" },
                        new WordCard { Word = "What is the Past Simple of 'see'?", Translation = "saw", ExampleSentence = null, ExampleTranslation = "'See' is an irregular verb: see → saw → seen.", Distractors = "see|seen|seeing|sees" }
                    }
                }
            }
        };

        var engAdvanced = new Course
        {
            Title = "Advanced English Writing",
            Description = "Develop your English writing skills for academic and professional purposes. B2-C1 level.",
            Level = ProficiencyLevel.B2,
            LanguageId = 1,
            OrderIndex = 3,
            Lessons = new List<Lesson>
            {
                new Lesson
                {
                    Title = "Essay Structure",
                    Description = "Learn how to write well-structured essays in English.",
                    Type = LessonType.Video,
                    VideoUrl = "https://www.youtube.com/watch?v=dQw4w9WgXcQ",
                    DurationMinutes = 25,
                    OrderIndex = 1,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "Furthermore", Translation = "Кроме того", ExampleSentence = "Furthermore, the data supports this.", ExampleTranslation = "Кроме того, данные это подтверждают.", Phonetic = "fur-ther-more" },
                        new WordCard { Word = "Nevertheless", Translation = "Тем не менее", ExampleSentence = "Nevertheless, we must continue.", ExampleTranslation = "Тем не менее, мы должны продолжать.", Phonetic = "nev-er-the-les" },
                        new WordCard { Word = "Consequently", Translation = "Следовательно", ExampleSentence = "Consequently, prices increased.", ExampleTranslation = "Следовательно, цены выросли.", Phonetic = "kon-si-kwent-lee" },
                        new WordCard { Word = "In contrast", Translation = "Напротив", ExampleSentence = "In contrast, the second study found...", ExampleTranslation = "Напротив, второе исследование...", Phonetic = "in kon-trast" },
                        new WordCard { Word = "Moreover", Translation = "Более того", ExampleSentence = "Moreover, there is evidence that...", ExampleTranslation = "Более того, есть доказательства...", Phonetic = "mor-oh-ver" },
                        new WordCard { Word = "However", Translation = "Однако", ExampleSentence = "However, this approach has limitations.", ExampleTranslation = "Однако у этого подхода есть ограничения.", Phonetic = "how-ev-er" }
                    }
                },
                new Lesson
                {
                    Title = "Academic Vocabulary",
                    Description = "Essential vocabulary for academic writing.",
                    Type = LessonType.Flashcards,
                    DurationMinutes = 20,
                    OrderIndex = 2,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "Significant", Translation = "Значительный", ExampleSentence = "The results are statistically significant.", ExampleTranslation = "Результаты статистически значимы.", Phonetic = "sig-NIF-ih-kent" },
                        new WordCard { Word = "Analyze", Translation = "Анализировать", ExampleSentence = "We need to analyze the data carefully.", ExampleTranslation = "Нам нужно тщательно проанализировать данные.", Phonetic = "AN-uh-lyz" },
                        new WordCard { Word = "Hypothesis", Translation = "Гипотеза", ExampleSentence = "The hypothesis was supported by evidence.", ExampleTranslation = "Гипотеза была подтверждена доказательствами.", Phonetic = "hy-POTH-uh-sis" },
                        new WordCard { Word = "Methodology", Translation = "Методология", ExampleSentence = "The methodology section describes our approach.", ExampleTranslation = "Раздел методологии описывает наш подход.", Phonetic = "meth-uh-DOL-uh-jee" },
                        new WordCard { Word = "Implications", Translation = "Последствия, выводы", ExampleSentence = "These findings have important implications.", ExampleTranslation = "Эти выводы имеют важные последствия.", Phonetic = "im-plih-KAY-shunz" }
                    }
                },
                new Lesson
                {
                    Title = "Academic Vocabulary Quiz",
                    Description = "Test your mastery of advanced academic vocabulary.",
                    Type = LessonType.Quiz,
                    DurationMinutes = 10,
                    OrderIndex = 3,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "What does 'hypothesis' mean?", Translation = "Гипотеза", ExampleSentence = null, ExampleTranslation = "A hypothesis is a proposed explanation for a phenomenon, tested through experiments.", Distractors = "Theory|Conclusion|Methodology" },
                        new WordCard { Word = "Choose the word meaning 'анализировать':", Translation = "Analyze", ExampleSentence = null, ExampleTranslation = "To analyze means to examine something in detail to understand it better.", Distractors = "Synthesize|Summarize|Cite" },
                        new WordCard { Word = "What is 'methodology'?", Translation = "Методология", ExampleSentence = null, ExampleTranslation = "Methodology describes the approach and methods used in research.", Distractors = "Hypothesis|Results|Discussion" },
                        new WordCard { Word = "'Furthermore' is used to:", Translation = "Add additional information", ExampleSentence = null, ExampleTranslation = "'Furthermore' adds supporting information to strengthen an argument.", Distractors = "Contrast ideas|Conclude|Introduce a topic" },
                        new WordCard { Word = "What does 'significant' mean in research?", Translation = "Значительный", ExampleSentence = null, ExampleTranslation = "Statistically significant means the result is unlikely due to chance.", Distractors = "Small|Random|Unclear" }
                    }
                }
            }
        };

        // === SPANISH ===

        var espTourist = new Course
        {
            Title = "Spanish for Tourists",
            Description = "Learn the most useful Spanish phrases for your next trip to Spain or Latin America.",
            Level = ProficiencyLevel.A1,
            LanguageId = 2,
            OrderIndex = 4,
            Lessons = new List<Lesson>
            {
                new Lesson
                {
                    Title = "Basic Spanish Phrases",
                    Description = "Essential words and phrases for everyday situations.",
                    Type = LessonType.Flashcards,
                    DurationMinutes = 15,
                    OrderIndex = 1,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "Hola", Translation = "Привет", ExampleSentence = "Hola, ¿cómo estás?", ExampleTranslation = "Привет, как дела?", Phonetic = "OH-lah" },
                        new WordCard { Word = "Gracias", Translation = "Спасибо", ExampleSentence = "Muchas gracias por tu ayuda.", ExampleTranslation = "Большое спасибо за твою помощь.", Phonetic = "GRAH-see-ahs" },
                        new WordCard { Word = "Por favor", Translation = "Пожалуйста", ExampleSentence = "Un café, por favor.", ExampleTranslation = "Один кофе, пожалуйста.", Phonetic = "por fah-VOR" },
                        new WordCard { Word = "Lo siento", Translation = "Извините", ExampleSentence = "Lo siento, no entiendo.", ExampleTranslation = "Извините, я не понимаю.", Phonetic = "loh see-EN-toh" },
                        new WordCard { Word = "¿Cuánto cuesta?", Translation = "Сколько стоит?", ExampleSentence = "¿Cuánto cuesta esta camisa?", ExampleTranslation = "Сколько стоит эта рубашка?", Phonetic = "KWAN-toh KWES-tah" },
                        new WordCard { Word = "Buenos días", Translation = "Доброе утро", ExampleSentence = "Buenos días, señor.", ExampleTranslation = "Доброе утро, сеньор.", Phonetic = "BWEH-nohs DEE-ahs" },
                        new WordCard { Word = "Adiós", Translation = "До свидания", ExampleSentence = "¡Adiós, hasta mañana!", ExampleTranslation = "До свидания, до завтра!", Phonetic = "ah-dee-OHS" },
                        new WordCard { Word = "Sí", Translation = "Да", ExampleSentence = "Sí, por supuesto.", ExampleTranslation = "Да, конечно.", Phonetic = "see" },
                        new WordCard { Word = "No", Translation = "Нет", ExampleSentence = "No, gracias.", ExampleTranslation = "Нет, спасибо.", Phonetic = "noh" },
                        new WordCard { Word = "¿Dónde está...?", Translation = "Где...?", ExampleSentence = "¿Dónde está el baño?", ExampleTranslation = "Где туалет?", Phonetic = "DON-deh es-TAH" }
                    }
                },
                new Lesson
                {
                    Title = "At the Restaurant",
                    Description = "Learn how to order food and drinks in Spanish.",
                    Type = LessonType.Listening,
                    DurationMinutes = 20,
                    OrderIndex = 2,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "La cuenta", Translation = "Счёт", ExampleSentence = "La cuenta, por favor.", ExampleTranslation = "Счёт, пожалуйста.", Phonetic = "lah KWEN-tah" },
                        new WordCard { Word = "Tengo hambre", Translation = "Я голоден", ExampleSentence = "Tengo mucha hambre.", ExampleTranslation = "Я очень голоден.", Phonetic = "TEN-goh AHM-breh" },
                        new WordCard { Word = "Quisiera...", Translation = "Я бы хотел...", ExampleSentence = "Quisiera una ensalada.", ExampleTranslation = "Я бы хотел салат.", Phonetic = "kee-see-EH-rah" },
                        new WordCard { Word = "El agua", Translation = "Вода", ExampleSentence = "Un vaso de agua, por favor.", ExampleTranslation = "Стакан воды, пожалуйста.", Phonetic = "el AH-gwah" },
                        new WordCard { Word = "El vino", Translation = "Вино", ExampleSentence = "Un vaso de vino tinto.", ExampleTranslation = "Бокал красного вина.", Phonetic = "el VEE-noh" },
                        new WordCard { Word = "La carne", Translation = "Мясо", ExampleSentence = "Quiero la carne asada.", ExampleTranslation = "Я хочу жареное мясо.", Phonetic = "lah KAR-neh" },
                        new WordCard { Word = "El pescado", Translation = "Рыба", ExampleSentence = "El pescado está delicioso.", ExampleTranslation = "Рыба очень вкусная.", Phonetic = "el pes-KAH-doh" },
                        new WordCard { Word = "Tengo sed", Translation = "Я хочу пить", ExampleSentence = "Tengo mucha sed.", ExampleTranslation = "Я очень хочу пить.", Phonetic = "TEN-goh sed" }
                    }
                },
                new Lesson
                {
                    Title = "Shopping Vocabulary",
                    Description = "Essential phrases for shopping in Spanish-speaking countries.",
                    Type = LessonType.Flashcards,
                    DurationMinutes = 15,
                    OrderIndex = 3,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "¿Tiene...?", Translation = "У вас есть...?", ExampleSentence = "¿Tiene camisas en talla mediana?", ExampleTranslation = "У вас есть рубашки среднего размера?", Phonetic = "TYEH-neh" },
                        new WordCard { Word = "Más barato", Translation = "Дешевле", ExampleSentence = "¿Tiene algo más barato?", ExampleTranslation = "У вас есть что-то подешевле?", Phonetic = "mahs bah-RAH-toh" },
                        new WordCard { Word = "El tamaño", Translation = "Размер", ExampleSentence = "¿Cuál es su tamaño?", ExampleTranslation = "Какой у вас размер?", Phonetic = "el tah-MAH-nyoh" },
                        new WordCard { Word = "Probarse", Translation = "Примерить", ExampleSentence = "¿Puedo probarme esta falda?", ExampleTranslation = "Могу я примерить эту юбку?", Phonetic = "proh-BAR-seh" },
                        new WordCard { Word = "La tarjeta", Translation = "Карта (банковская)", ExampleSentence = "Puedo pagar con tarjeta.", ExampleTranslation = "Я могу оплатить картой.", Phonetic = "lah tar-HEH-tah" }
                    }
                },
                new Lesson
                {
                    Title = "Spanish Phrases Quiz",
                    Description = "Test your knowledge of essential Spanish travel phrases.",
                    Type = LessonType.Quiz,
                    DurationMinutes = 10,
                    OrderIndex = 4,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "How do you say 'Спасибо' in Spanish?", Translation = "Gracias", ExampleSentence = null, ExampleTranslation = "'Gracias' is the most common way to say thank you in Spanish.", Distractors = "Hola|Por favor|Lo siento" },
                        new WordCard { Word = "What does '¿Dónde está?' mean?", Translation = "Где...?", ExampleSentence = null, ExampleTranslation = "'¿Dónde está?' is used to ask for location of something.", Distractors = "Сколько стоит?|Что это?|Кто это?" },
                        new WordCard { Word = "Choose the correct translation for 'Счёт, пожалуйста':", Translation = "La cuenta, por favor", ExampleSentence = null, ExampleTranslation = "'La cuenta' means 'the bill' in a restaurant context.", Distractors = "La mesa, por favor|El menú, por favor|La cuenta, gracias" },
                        new WordCard { Word = "What does 'Tengo hambre' mean?", Translation = "Я голоден", ExampleSentence = null, ExampleTranslation = "'Tengo hambre' literally means 'I have hunger' — Spanish uses 'tener' for states.", Distractors = "Я хочу пить|Я устал|Мне холодно" },
                        new WordCard { Word = "How do you ask 'Сколько это стоит?'?", Translation = "¿Cuánto cuesta?", ExampleSentence = null, ExampleTranslation = "'¿Cuánto cuesta?' is the standard way to ask about price.", Distractors = "¿Dónde está?|¿Qué es esto?|¿Cómo se dice?" }
                    }
                },
                new Lesson
                {
                    Title = "Restaurant Dialogues",
                    Description = "Read realistic restaurant conversations in Spanish with translations.",
                    Type = LessonType.Reading,
                    DurationMinutes = 15,
                    OrderIndex = 5,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "Ordering Food", Translation = "Заказ еды", ExampleSentence = "— Quisiera una ensalada, por favor. — ¿Y para beber? — Un vaso de agua, gracias.", ExampleTranslation = "Key phrases: quisiera (я бы хотел), ensalada (салат), para beber (пить)" },
                        new WordCard { Word = "Asking for the Bill", Translation = "Просьба о счёте", ExampleSentence = "— La cuenta, por favor. — ¿Paga con tarjeta o en efectivo? — Con tarjeta, por favor.", ExampleTranslation = "Key phrases: cuenta (счёт), tarjeta (карта), efectivo (наличные)" },
                        new WordCard { Word = "At the Café", Translation = "В кафе", ExampleSentence = "— ¿Qué desea? — Un café con leche, por favor. — ¿Algo más? — No, gracias, eso es todo.", ExampleTranslation = "Key phrases: desea (желаете), café con leche (кофе с молоком), eso es todo (это всё)" },
                        new WordCard { Word = "Making a Complaint", Translation = "Жалоба", ExampleSentence = "— Disculpe, la comida está fría. — Lo siento mucho. Le traigo otra. — Gracias.", ExampleTranslation = "Key phrases: disculpe (извините), fría (холодная), traigo (приношу)" }
                    }
                }
            }
        };

        var espIntermediate = new Course
        {
            Title = "Intermediate Spanish Grammar",
            Description = "Deepen your understanding of Spanish grammar with intermediate topics.",
            Level = ProficiencyLevel.B1,
            LanguageId = 2,
            OrderIndex = 5,
            Lessons = new List<Lesson>
            {
                new Lesson
                {
                    Title = "Past Tenses: Pretérito vs Imperfecto",
                    Description = "Learn the difference between the two main past tenses in Spanish.",
                    Type = LessonType.Grammar,
                    DurationMinutes = 25,
                    OrderIndex = 1,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "Ayer comí", Translation = "Вчера я ел", ExampleSentence = "Ayer comí paella.", ExampleTranslation = "Вчера я ел паэлью.", Phonetic = "ah-YER coh-MEE" },
                        new WordCard { Word = "Cuando era niño", Translation = "Когда я был ребёнком", ExampleSentence = "Cuando era niño, vivía en Madrid.", ExampleTranslation = "Когда я был ребёнком, я жил в Мадриде.", Phonetic = "KWAN-doh EH-rah NEE-nyoh" },
                        new WordCard { Word = "Siempre", Translation = "Всегда", ExampleSentence = "Siempre me gustó cantar.", ExampleTranslation = "Мне всегда нравилось петь.", Phonetic = "syehm-preh" },
                        new WordCard { Word = "Nunca", Translation = "Никогда", ExampleSentence = "Nunca he estado en España.", ExampleTranslation = "Я никогда не был в Испании.", Phonetic = "NOON-kah" }
                    }
                }
            }
        };

        // === FRENCH ===

        var frBeginner = new Course
        {
            Title = "French for Beginners",
            Description = "Discover the beauty of the French language. Start speaking from lesson one!",
            Level = ProficiencyLevel.A1,
            LanguageId = 3,
            OrderIndex = 6,
            Lessons = new List<Lesson>
            {
                new Lesson
                {
                    Title = "French Basics",
                    Description = "Essential French words and greetings.",
                    Type = LessonType.Flashcards,
                    DurationMinutes = 15,
                    OrderIndex = 1,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "Bonjour", Translation = "Привет", ExampleSentence = "Bonjour, comment allez-vous?", ExampleTranslation = "Привет, как вы?", Phonetic = "bon-ZHOOR" },
                        new WordCard { Word = "Merci", Translation = "Спасибо", ExampleSentence = "Merci beaucoup!", ExampleTranslation = "Большое спасибо!", Phonetic = "mair-SEE" },
                        new WordCard { Word = "S'il vous plaît", Translation = "Пожалуйста", ExampleSentence = "Un café, s'il vous plaît.", ExampleTranslation = "Кофе, пожалуйста.", Phonetic = "seel voo PLEH" },
                        new WordCard { Word = "Au revoir", Translation = "До свидания", ExampleSentence = "Au revoir et bonne journée!", ExampleTranslation = "До свидания, хорошего дня!", Phonetic = "oh ruh-VWAHR" },
                        new WordCard { Word = "Excusez-moi", Translation = "Извините", ExampleSentence = "Excusez-moi, où est la gare?", ExampleTranslation = "Извините, где вокзал?", Phonetic = "ehk-skew-zay MWAH" },
                        new WordCard { Word = "Oui", Translation = "Да", ExampleSentence = "Oui, bien sûr.", ExampleTranslation = "Да, конечно.", Phonetic = "wee" },
                        new WordCard { Word = "Non", Translation = "Нет", ExampleSentence = "Non, merci.", ExampleTranslation = "Нет, спасибо.", Phonetic = "noh" },
                        new WordCard { Word = "Je m'appelle...", Translation = "Меня зовут...", ExampleSentence = "Je m'appelle Marie.", ExampleTranslation = "Меня зовут Мария.", Phonetic = "zhuh ma-PEL" },
                        new WordCard { Word = "L'addition", Translation = "Счёт (в ресторане)", ExampleSentence = "L'addition, s'il vous plaît.", ExampleTranslation = "Счёт, пожалуйста.", Phonetic = "lah-dee-SYON" }
                    }
                },
                new Lesson
                {
                    Title = "French for Shopping",
                    Description = "Essential French phrases for shopping.",
                    Type = LessonType.Flashcards,
                    DurationMinutes = 12,
                    OrderIndex = 2,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "Combien?", Translation = "Сколько?", ExampleSentence = "Combien ça coûte?", ExampleTranslation = "Сколько это стоит?", Phonetic = "kom-BYEN" },
                        new WordCard { Word = "C'est cher", Translation = "Это дорого", ExampleSentence = "C'est trop cher!", ExampleTranslation = "Это слишком дорого!", Phonetic = "say sher" },
                        new WordCard { Word = "C'est bon marché", Translation = "Это дёшево", ExampleSentence = "Ce restaurant est bon marché.", ExampleTranslation = "Этот ресторан недорогой.", Phonetic = "say bon mar-SHAY" },
                        new WordCard { Word = "Le magasin", Translation = "Магазин", ExampleSentence = "Où est le magasin?", ExampleTranslation = "Где магазин?", Phonetic = "luh ma-ga-ZEN" }
                    }
                },
                new Lesson
                {
                    Title = "French Basics Quiz",
                    Description = "Test your knowledge of essential French words and phrases.",
                    Type = LessonType.Quiz,
                    DurationMinutes = 10,
                    OrderIndex = 3,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "How do you say 'Спасибо' in French?", Translation = "Merci", ExampleSentence = null, ExampleTranslation = "'Merci' is the standard way to say thank you. Add 'beaucoup' for 'thank you very much'.", Distractors = "Bonjour|S'il vous plaît|Au revoir" },
                        new WordCard { Word = "What does 'S'il vous plaît' mean?", Translation = "Пожалуйста", ExampleSentence = null, ExampleTranslation = "'S'il vous plaît' literally means 'if it pleases you' — used for polite requests.", Distractors = "Привет|Извините|До свидания" },
                        new WordCard { Word = "Choose the correct translation for 'До свидания':", Translation = "Au revoir", ExampleSentence = null, ExampleTranslation = "'Au revoir' literally means 'to the seeing again' — until we see again.", Distractors = "Bonjour|Merci|Excusez-moi" },
                        new WordCard { Word = "What is 'Je m'appelle...' used for?", Translation = "Представление (Меня зовут...)", ExampleSentence = null, ExampleTranslation = "'Je m'appelle' means 'My name is' — essential for introductions.", Distractors = "Заказ еды|Покупка|Вопрос о цене" },
                        new WordCard { Word = "How do you ask 'Сколько это стоит?'?", Translation = "Combien ça coûte?", ExampleSentence = null, ExampleTranslation = "'Combien' means 'how much' — used for asking prices.", Distractors = "Où est...?|Comment allez-vous?|Qu'est-ce que c'est?" }
                    }
                },
                new Lesson
                {
                    Title = "French for Travel Reading",
                    Description = "Read practical French dialogues for traveling in France.",
                    Type = LessonType.Reading,
                    DurationMinutes = 15,
                    OrderIndex = 4,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "At the Hotel", Translation = "В отеле", ExampleSentence = "— Bonjour, j'ai une réservation. — Votre nom, s'il vous plaît? — Dupont. — Voilà, votre clé.", ExampleTranslation = "Key phrases: réservation (бронь), nom (имя), clé (ключ)" },
                        new WordCard { Word = "At the Train Station", Translation = "На вокзале", ExampleSentence = "— Un billet pour Paris, s'il vous plaît. — Aller simple ou aller-retour? — Aller-retour, sil vous plaît.", ExampleTranslation = "Key phrases: billet (билет), aller simple (в один конец), aller-retour (туда и обратно)" },
                        new WordCard { Word = "At the Market", Translation = "На рынке", ExampleSentence = "— Je voudrais un kilo de pommes. — Voilà. Ça fait trois euros. — Merci, au revoir!", ExampleTranslation = "Key phrases: voudrais (хотел бы), kilo (килограмм), pommes (яблоки)" }
                    }
                }
            }
        };

        // === GERMAN ===

        var deTravel = new Course
        {
            Title = "German for Travelers",
            Description = "Master essential German phrases for your trip to Germany, Austria, or Switzerland.",
            Level = ProficiencyLevel.A1,
            LanguageId = 4,
            OrderIndex = 7,
            Lessons = new List<Lesson>
            {
                new Lesson
                {
                    Title = "German Greetings",
                    Description = "Learn how to greet people in German.",
                    Type = LessonType.Flashcards,
                    DurationMinutes = 12,
                    OrderIndex = 1,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "Guten Tag", Translation = "Добрый день", ExampleSentence = "Guten Tag, wie geht es Ihnen?", ExampleTranslation = "Добрый день, как дела?", Phonetic = "GOO-ten tahk" },
                        new WordCard { Word = "Guten Morgen", Translation = "Доброе утро", ExampleSentence = "Guten Morgen! Hast du gut geschlafen?", ExampleTranslation = "Доброе утро! Хорошо спал?", Phonetic = "GOO-ten MOR-gen" },
                        new WordCard { Word = "Danke", Translation = "Спасибо", ExampleSentence = "Vielen Danke!", ExampleTranslation = "Большое спасибо!", Phonetic = "DAHN-keh" },
                        new WordCard { Word = "Bitte", Translation = "Пожалуйста", ExampleSentence = "Ein Bier, bitte.", ExampleTranslation = "Одно пиво, пожалуйста.", Phonetic = "BIT-teh" },
                        new WordCard { Word = "Tschüss", Translation = "Пока", ExampleSentence = "Tschüss, bis morgen!", ExampleTranslation = "Пока, до завтра!", Phonetic = "choos" },
                        new WordCard { Word = "Entschuldigung", Translation = "Извините", ExampleSentence = "Entschuldigung, wo ist der Bahnhof?", ExampleTranslation = "Извините, где вокзал?", Phonetic = "ent-SHOOL-dee-goong" },
                        new WordCard { Word = "Wie viel?", Translation = "Сколько?", ExampleSentence = "Wie viel kostet das?", ExampleTranslation = "Сколько это стоит?", Phonetic = "vee feel" },
                        new WordCard { Word = "Das ist gut", Translation = "Это хорошо", ExampleSentence = "Das ist sehr gut!", ExampleTranslation = "Это очень хорошо!", Phonetic = "dahs ist goot" }
                    }
                },
                new Lesson
                {
                    Title = "German Greetings Quiz",
                    Description = "Test your knowledge of German greetings and travel phrases.",
                    Type = LessonType.Quiz,
                    DurationMinutes = 10,
                    OrderIndex = 2,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "How do you say 'Добрый день' in German?", Translation = "Guten Tag", ExampleSentence = null, ExampleTranslation = "'Guten Tag' is the standard formal greeting used during the day.", Distractors = "Guten Morgen|Tschüss|Danke" },
                        new WordCard { Word = "What does 'Danke' mean?", Translation = "Спасибо", ExampleSentence = null, ExampleTranslation = "'Danke' means thank you. 'Bitte' can mean both 'please' and 'you're welcome'.", Distractors = "Bitte|Entschuldigung|Tschüss" },
                        new WordCard { Word = "Choose the correct translation for 'Извините':", Translation = "Entschuldigung", ExampleSentence = null, ExampleTranslation = "'Entschuldigung' literally means 'excuse' — used to apologize or get attention.", Distractors = "Guten Tag|Danke|Tschüss" },
                        new WordCard { Word = "What does 'Wie viel kostet das?' mean?", Translation = "Сколько это стоит?", ExampleSentence = null, ExampleTranslation = "'Wie viel' = how much, 'kostet' = costs, 'das' = this/that.", Distractors = "Где это?|Что это?|Кто это?" },
                        new WordCard { Word = "How do you say 'Пока' in German?", Translation = "Tschüss", ExampleSentence = null, ExampleTranslation = "'Tschüss' is an informal way to say goodbye, like 'bye' in English.", Distractors = "Guten Tag|Danke|Bitte" }
                    }
                },
                new Lesson
                {
                    Title = "At the Hotel in German",
                    Description = "Read practical German dialogues for hotel situations.",
                    Type = LessonType.Reading,
                    DurationMinutes = 15,
                    OrderIndex = 3,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "Checking In", Translation = "Регистрация", ExampleSentence = "— Guten Tag, ich habe eine Reservierung. — Namens bitte? — Müller. — Hier ist Ihr Schlüssel, Zimmer 205.", ExampleTranslation = "Key phrases: Reservierung (бронь), Name (имя), Schlüssel (ключ), Zimmer (номер)" },
                        new WordCard { Word = "Asking for Directions", Translation = "Расспросы о направлениях", ExampleSentence = "— Entschuldigung, wo ist das Restaurant? — Im Erdgeschoss, links. — Danke schön!", ExampleTranslation = "Key phrases: Restaurant (ресторан), Erdgeschoss (первый этаж), links (налево)" },
                        new WordCard { Word = "Checking Out", Translation = "Выезд из отеля", ExampleSentence = "— Guten Morgen, ich möchte auschecken. — Haben Sie Ihren Schlüssel? — Ja, hier bitte. — Das macht 85 Euro.", ExampleTranslation = "Key phrases: auschecken (выписываться), möchte (хочу), Euro (евро)" }
                    }
                }
            }
        };

        // === JAPANESE ===

        var jaBeginner = new Course
        {
            Title = "Japanese for Absolute Beginners",
            Description = "Start learning Japanese from scratch! Hiragana, basic grammar, and common phrases.",
            Level = ProficiencyLevel.A1,
            LanguageId = 5,
            OrderIndex = 8,
            Lessons = new List<Lesson>
            {
                new Lesson
                {
                    Title = "Basic Japanese Phrases",
                    Description = "Essential Japanese words for everyday use.",
                    Type = LessonType.Flashcards,
                    DurationMinutes = 20,
                    OrderIndex = 1,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "こんにちは (Konnichiwa)", Translation = "Привет", ExampleSentence = "Konnichiwa, ogenki desu ka?", ExampleTranslation = "Привет, как дела?", Phonetic = "kon-ni-chi-wa" },
                        new WordCard { Word = "ありがとう (Arigatou)", Translation = "Спасибо", ExampleSentence = "Arigatou gozaimasu!", ExampleTranslation = "Большое спасибо!", Phonetic = "a-ri-ga-toh" },
                        new WordCard { Word = "すみません (Sumimasen)", Translation = "Извините", ExampleSentence = "Sumimasen, eki wa doko desu ka?", ExampleTranslation = "Извините, где станция?", Phonetic = "su-mi-ma-sen" },
                        new WordCard { Word = "はい (Hai)", Translation = "Да", ExampleSentence = "Hai, wakarimashita.", ExampleTranslation = "Да, понял.", Phonetic = "hai" },
                        new WordCard { Word = "いいえ (Iie)", Translation = "Нет", ExampleSentence = "Iie, kekkou desu.", ExampleTranslation = "Нет, мне достаточно.", Phonetic = "i-i-e" },
                        new WordCard { Word = "さようなら (Sayounara)", Translation = "До свидания", ExampleSentence = "Sayounara, mata ne!", ExampleTranslation = "До свидания, пока!", Phonetic = "sa-yo-u-na-ra" },
                        new WordCard { Word = "お願いします (Onegaishimasu)", Translation = "Пожалуйста (просьба)", ExampleSentence = "Kore wo kudasai, onegaishimasu.", ExampleTranslation = "Это, пожалуйста.", Phonetic = "o-ne-ga-i-shi-ma-su" },
                        new WordCard { Word = "わかりました (Wakarimashita)", Translation = "Понял", ExampleSentence = "Hai, wakarimashita!", ExampleTranslation = "Да, понял!", Phonetic = "wa-ka-ri-ma-shi-ta" }
                    }
                },
                new Lesson
                {
                    Title = "Numbers in Japanese",
                    Description = "Learn to count from 1 to 10 in Japanese.",
                    Type = LessonType.Flashcards,
                    DurationMinutes = 10,
                    OrderIndex = 2,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "一 (Ichi)", Translation = "Один", Phonetic = "i-chi" },
                        new WordCard { Word = "二 (Ni)", Translation = "Два", Phonetic = "ni" },
                        new WordCard { Word = "三 (San)", Translation = "Три", Phonetic = "san" },
                        new WordCard { Word = "四 (Yon / Shi)", Translation = "Четыре", Phonetic = "yo-shi" },
                        new WordCard { Word = "五 (Go)", Translation = "Пять", Phonetic = "go" },
                        new WordCard { Word = "六 (Roku)", Translation = "Шесть", Phonetic = "ro-ku" },
                        new WordCard { Word = "七 (Nana / Shichi)", Translation = "Семь", Phonetic = "na-na" },
                        new WordCard { Word = "八 (Hachi)", Translation = "Восемь", Phonetic = "ha-chi" },
                        new WordCard { Word = "九 (Kyuu / Ku)", Translation = "Девять", Phonetic = "kyu" },
                        new WordCard { Word = "十 (Juu)", Translation = "Десять", Phonetic = "ju" }
                    }
                },
                new Lesson
                {
                    Title = "Self Introduction (Jikoshoukai)",
                    Description = "Learn to introduce yourself in Japanese — a cultural essential.",
                    Type = LessonType.Flashcards,
                    DurationMinutes = 15,
                    OrderIndex = 3,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "はじめまして (Hajimemashite)", Translation = "Приятно познакомиться", ExampleSentence = "Hajimemashite, Tanaka desu.", ExampleTranslation = "Приятно познакомиться, я Танака.", Phonetic = "ha-ji-me-ma-shi-te" },
                        new WordCard { Word = "マイクルです (Maikuru desu)", Translation = "Я Майкл", ExampleSentence = "Watashi wa Maikuru desu.", ExampleTranslation = "Я — Майкл.", Phonetic = "mai-ku-ru de-su" },
                        new WordCard { Word = "アメリカじんです (Amerika-jin desu)", Translation = "Я американец", ExampleSentence = "Amerika-jin desu.", ExampleTranslation = "Я американец.", Phonetic = "a-me-ri-ka ji-n de-su" },
                        new WordCard { Word = "どうぞよろしく (Douzo yoroshiku)", Translation = "Прошу о знакомстве", ExampleSentence = "Douzo yoroshiku onegaishimasu.", ExampleTranslation = "Прошу о знакомстве.", Phonetic = "do-u-zo yo-ro-shi-ku" },
                        new WordCard { Word = "よろしくお願いします (Yoroshiku onegaishimasu)", Translation = "Рад знакомству (вежливо)", ExampleSentence = "Yoroshiku onegaishimasu.", ExampleTranslation = "Рад знакомству.", Phonetic = "yo-ro-shi-ku o-ne-ga-i-shi-ma-su" }
                    }
                },
                new Lesson
                {
                    Title = "Japanese Basics Quiz",
                    Description = "Test your knowledge of basic Japanese phrases and numbers.",
                    Type = LessonType.Quiz,
                    DurationMinutes = 10,
                    OrderIndex = 4,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "How do you say 'Привет' in Japanese?", Translation = "こんにちは (Konnichiwa)", ExampleSentence = null, ExampleTranslation = "'Konnichiwa' is a standard daytime greeting in Japanese.", Distractors = "ありがとう|さようなら|すみません" },
                        new WordCard { Word = "What does 'ありがとう (Arigatou)' mean?", Translation = "Спасибо", ExampleSentence = null, ExampleTranslation = "'Arigatou' means thank you. Add 'gozaimasu' for a more polite form.", Distractors = "Привет|Извините|До свидания" },
                        new WordCard { Word = "What number is '三 (San)'?", Translation = "Три", ExampleSentence = null, ExampleTranslation = "'San' is the Japanese word for the number three.", Distractors = "Один|Два|Пять" },
                        new WordCard { Word = "Choose the correct translation for 'Да':", Translation = "はい (Hai)", ExampleSentence = null, ExampleTranslation = "'Hai' means yes/okay — it's also used to acknowledge someone is speaking.", Distractors = "いいえ|すみません|お願いします" },
                        new WordCard { Word = "What does 'はじめまして (Hajimemashite)' mean?", Translation = "Приятно познакомиться", ExampleSentence = null, ExampleTranslation = "'Hajimemashite' is said when meeting someone for the first time.", Distractors = "Спасибо|Извините|До свидания" }
                    }
                }
            }
        };

        // === ENGLISH EXPANDED ===

        var engListening = new Course
        {
            Title = "English Listening Practice",
            Description = "Train your ear with real English audio. Perfect for improving listening comprehension at A2-B1 level.",
            Level = ProficiencyLevel.A2,
            LanguageId = 1,
            OrderIndex = 4,
            Lessons = new List<Lesson>
            {
                new Lesson
                {
                    Title = "Everyday Conversations",
                    Description = "Listen and understand common English dialogues.",
                    Type = LessonType.Listening,
                    DurationMinutes = 20,
                    OrderIndex = 1,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "How's it going?", Translation = "Как дела?", ExampleTranslation = "A casual way to ask someone how they are doing." },
                        new WordCard { Word = "I'm running late", Translation = "Я опаздываю", ExampleTranslation = "Used when you're going to be late for something." },
                        new WordCard { Word = "Let me think about it", Translation = "Дай подумаю", ExampleTranslation = "A polite way to delay making a decision." },
                        new WordCard { Word = "Could you repeat that?", Translation = "Можете повторить?", ExampleTranslation = "Ask this when you didn't hear something clearly." },
                        new WordCard { Word = "I'll get back to you", Translation = "Я отвечу вам позже", ExampleTranslation = "Promise to respond or follow up later." },
                        new WordCard { Word = "That makes sense", Translation = "Это имеет смысл", ExampleTranslation = "Express agreement or understanding." },
                        new WordCard { Word = "I'm not sure about that", Translation = "Я не уверен в этом", ExampleTranslation = "Express uncertainty politely." },
                        new WordCard { Word = "What do you think?", Translation = "Что ты думаешь?", ExampleTranslation = "Ask for someone's opinion." }
                    }
                },
                new Lesson
                {
                    Title = "Listening Comprehension Quiz",
                    Description = "Test your understanding of spoken English phrases.",
                    Type = LessonType.Quiz,
                    DurationMinutes = 15,
                    OrderIndex = 2,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "What does 'I'm running late' mean?", Translation = "Я опаздываю", ExampleSentence = null, ExampleTranslation = "This phrase is used when you're going to arrive later than expected.", Distractors = "Я ухожу|Я устал|Я голоден" },
                        new WordCard { Word = "When someone says 'Let me think', they are:", Translation = "Taking time to consider", ExampleSentence = null, ExampleTranslation = null, Distractors = "Asking for help|Going to sleep|Ordering food" },
                        new WordCard { Word = "'Could you repeat that?' is used when:", Translation = "You didn't hear clearly", ExampleSentence = null, ExampleTranslation = "A polite request to hear something again.", Distractors = "You agree|You're angry|You're leaving" },
                        new WordCard { Word = "What is a polite response to 'Thank you'?", Translation = "You're welcome", ExampleSentence = null, ExampleTranslation = "'You're welcome' is the standard polite response.", Distractors = "No problem|That's right|I know" },
                        new WordCard { Word = "'That makes sense' expresses:", Translation = "Understanding", ExampleSentence = null, ExampleTranslation = "Used when you understand and agree with something.", Distractors = "Anger|Confusion|Sadness" }
                    }
                },
                new Lesson
                {
                    Title = "Listening Matching",
                    Description = "Match spoken English phrases with their meanings.",
                    Type = LessonType.Matching,
                    DurationMinutes = 12,
                    OrderIndex = 3,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "Break a leg!", Translation = "Удачи!", ExampleSentence = "An idiom meaning good luck, especially before a performance." },
                        new WordCard { Word = "Hit the books", Translation = "Учиться усердно", ExampleTranslation = "Study hard, especially before an exam." },
                        new WordCard { Word = "Piece of cake", Translation = "Лёгкая задача", ExampleTranslation = "Something very easy to do." },
                        new WordCard { Word = "Under the weather", Translation = "Нездоровится", ExampleTranslation = "Feeling sick or unwell." },
                        new WordCard { Word = "Hang in there", Translation = "Держись!", ExampleTranslation = "Don't give up, keep trying." },
                        new WordCard { Word = "Ball is in your court", Translation = "Твоя очередь действовать", ExampleTranslation = "It's your turn to make a decision or take action." }
                    }
                }
            }
        };

        var engVocabBuilder = new Course
        {
            Title = "English Vocabulary Builder",
            Description = "Expand your vocabulary with interactive exercises. Matching, fill-in-the-blank, and flashcards for B1 learners.",
            Level = ProficiencyLevel.B1,
            LanguageId = 1,
            OrderIndex = 5,
            Lessons = new List<Lesson>
            {
                new Lesson
                {
                    Title = "Emotions & Feelings",
                    Description = "Learn to express emotions and feelings in English.",
                    Type = LessonType.Flashcards,
                    DurationMinutes = 15,
                    OrderIndex = 1,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "Excited", Translation = "Возбуждённый", ExampleSentence = "I'm so excited about the trip!", ExampleTranslation = "Я так впечатлён поездкой!", Phonetic = "ik-SAY-tid" },
                        new WordCard { Word = "Anxious", Translation = "Тревожный", ExampleSentence = "I feel anxious before exams.", ExampleTranslation = "Я чувствую тревогу перед экзаменами.", Phonetic = "ANK-shus" },
                        new WordCard { Word = "Grateful", Translation = "Благодарный", ExampleSentence = "I'm grateful for your help.", ExampleTranslation = "Я благодарен за вашу помощь.", Phonetic = "GREYT-ful" },
                        new WordCard { Word = "Frustrated", Translation = "Разочарованный", ExampleSentence = "I'm frustrated with this problem.", ExampleTranslation = "Я расстроен этой проблемой.", Phonetic = "FRUSS-tray-tid" },
                        new WordCard { Word = "Content", Translation = "Довольный", ExampleSentence = "I'm content with my life.", ExampleTranslation = "Я доволен своей жизнью.", Phonetic = "kuhn-TENT" },
                        new WordCard { Word = "Nostalgic", Translation = "Тоскующий по прошлому", ExampleSentence = "Old photos make me nostalgic.", ExampleTranslation = "Старые фото вызывают ностальгию.", Phonetic = "nos-TAL-jik" }
                    }
                },
                new Lesson
                {
                    Title = "Emotions Matching",
                    Description = "Match emotion words with their meanings.",
                    Type = LessonType.Matching,
                    DurationMinutes = 10,
                    OrderIndex = 2,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "Ecstatic", Translation = "В восторге", ExampleTranslation = "Extremely happy and excited." },
                        new WordCard { Word = "Melancholy", Translation = "Меланхолия", ExampleTranslation = "A deep, gentle sadness." },
                        new WordCard { Word = "Elated", Translation = "Превознесённый", ExampleTranslation = "Very happy and proud." },
                        new WordCard { Word = "Despondent", Translation = "Упавший духом", ExampleTranslation = "In low spirits from loss of hope." },
                        new WordCard { Word = "Euphoric", Translation = "Эйфорический", ExampleTranslation = "Intensely happy and confident." },
                        new WordCard { Word = "Pensive", Translation = "Задумчивый", ExampleTranslation = "Deeply or seriously thinking." }
                    }
                },
                new Lesson
                {
                    Title = "Fill in the Blanks: Adjectives",
                    Description = "Complete sentences with the correct adjective.",
                    Type = LessonType.FillInBlank,
                    DurationMinutes = 15,
                    OrderIndex = 3,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "She felt very _ after winning the award.", Translation = "proud", ExampleSentence = "She felt very proud after winning the award.", ExampleTranslation = "Гордый — feeling deep pleasure from achievements." },
                        new WordCard { Word = "The movie was so _ that I fell asleep.", Translation = "boring", ExampleSentence = "The movie was so boring that I fell asleep.", ExampleTranslation = "Скучный — not interesting; making you feel tired." },
                        new WordCard { Word = "He was _ when he heard the bad news.", Translation = "devastated", ExampleSentence = "He was devastated when he heard the bad news.", ExampleTranslation = "Опустошённый — extremely upset and shocked." },
                        new WordCard { Word = "The weather is _ today, let's go outside.", Translation = "beautiful", ExampleSentence = "The weather is beautiful today, let's go outside.", ExampleTranslation = "Красивый — very pleasant and attractive." },
                        new WordCard { Word = "I'm so _ to see you after so long!", Translation = "thrilled", ExampleSentence = "I'm so thrilled to see you after so long!", ExampleTranslation = "В восторге — extremely happy and excited." },
                        new WordCard { Word = "This task is quite _, I need more time.", Translation = "challenging", ExampleSentence = "This task is quite challenging, I need more time.", ExampleTranslation = "Сложный — difficult in an interesting way." }
                    }
                }
            }
        };

        // === SPANISH EXPANDED ===

        var espDailyConversations = new Course
        {
            Title = "Spanish Daily Conversations",
            Description = "Learn to handle everyday situations in Spanish — from greetings to making friends. A2 level.",
            Level = ProficiencyLevel.A2,
            LanguageId = 2,
            OrderIndex = 6,
            Lessons = new List<Lesson>
            {
                new Lesson
                {
                    Title = "Meeting New People",
                    Description = "Essential phrases for introducing yourself and meeting others.",
                    Type = LessonType.Flashcards,
                    DurationMinutes = 15,
                    OrderIndex = 1,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "¿Cómo te llamas?", Translation = "Как тебя зовут?", ExampleSentence = "Hola, ¿cómo te llamas? — Me llamo Carlos.", ExampleTranslation = "Привет, как тебя зовут? — Меня зовут Карлос.", Phonetic = "KOH-moh teh YAH-mahs" },
                        new WordCard { Word = "¿De dónde eres?", Translation = "Откуда ты?", ExampleSentence = "¿De dónde eres? — Soy de Rusia.", ExampleTranslation = "Откуда ты? — Я из России.", Phonetic = "deh DON-deh EH-rehs" },
                        new WordCard { Word = "¿Cuántos años tienes?", Translation = "Сколько тебе лет?", ExampleSentence = "¿Cuántos años tienes? — Tengo veinticinco.", ExampleTranslation = "Сколько тебе лет? — Мне двадцать пять.", Phonetic = "KWAN-tohs AH-nyohs TYEH-ness" },
                        new WordCard { Word = "¿Qué te gusta hacer?", Translation = "Что тебе нравится делать?", ExampleSentence = "¿Qué te gusta hacer? — Me gusta leer.", ExampleTranslation = "Что тебе нравится делать? — Мне нравится читать.", Phonetic = "keh teh GOO-stah ah-SEHR" },
                        new WordCard { Word = "Encantado/a", Translation = "Очень приятно", ExampleSentence = "Encantado de conocerte.", ExampleTranslation = "Очень приятно познакомиться.", Phonetic = "en-kahn-TAH-doh" }
                    }
                },
                new Lesson
                {
                    Title = "At the Pharmacy",
                    Description = "Learn how to communicate at a pharmacy in Spanish.",
                    Type = LessonType.Reading,
                    DurationMinutes = 15,
                    OrderIndex = 2,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "La farmacia", Translation = "Аптека", ExampleSentence = "— Buenos días, ¿en qué puedo ayudarle? — Tengo dolor de cabeza. — Le recomiendo este medicamento.", ExampleTranslation = "Key words: farmacia (аптека), dolor (боль), cabeza (голова), medicamento (лекарство)" },
                        new WordCard { Word = "Me duele...", Translation = "У меня болит...", ExampleSentence = "— ¿Qué le ocurre? — Me duele el estómago.", ExampleTranslation = "Key words: duele (болит), estómago (желудок), garganta (горло)" },
                        new WordCard { Word = "Receta médica", Translation = "Рецепт врача", ExampleSentence = "— ¿Tiene la receta? — Sí, aquí la tiene.", ExampleTranslation = "Key words: receta (рецепт), médico (врач), sin receta (без рецепта)" }
                    }
                },
                new Lesson
                {
                    Title = "Daily Conversations Quiz",
                    Description = "Test your knowledge of Spanish daily conversation phrases.",
                    Type = LessonType.Quiz,
                    DurationMinutes = 10,
                    OrderIndex = 3,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "How do you ask 'What's your name?' in Spanish?", Translation = "¿Cómo te llamas?", ExampleSentence = null, ExampleTranslation = "'¿Cómo te llamas?' is the standard informal way to ask someone's name.", Distractors = "¿De dónde eres?|¿Cuántos años tienes?|¿Qué haces?" },
                        new WordCard { Word = "What does 'Tengo veinticinco' mean?", Translation = "Мне 25 лет", ExampleSentence = null, ExampleTranslation = "'Tengo' + number + 'años' = I am [number] years old.", Distractors = "Мне 25 долларов|У меня 25 книг|Я 25 раз" },
                        new WordCard { Word = "'¿De dónde eres?' asks about:", Translation = "Where someone is from", ExampleSentence = null, ExampleTranslation = "'De dónde' = from where, 'eres' = you are.", Distractors = "What someone does|How someone feels|When someone was born" },
                        new WordCard { Word = "Choose the translation for 'Очень приятно':", Translation = "Encantado", ExampleSentence = null, ExampleTranslation = "'Encantado' literally means 'delighted' — used when meeting someone.", Distractors = "Gracias|Lo siento|Por favor" },
                        new WordCard { Word = "'¿Qué te gusta hacer?' means:", Translation = "What do you like to do?", ExampleSentence = null, ExampleTranslation = "'Gusta' = like, 'hacer' = to do.", Distractors = "Where do you live?|How old are you?|What's your name?" }
                    }
                },
                new Lesson
                {
                    Title = "Spanish Phrases Matching",
                    Description = "Match Spanish phrases with their Russian translations.",
                    Type = LessonType.Matching,
                    DurationMinutes = 12,
                    OrderIndex = 4,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "Buen provecho", Translation = "Приятного аппетита", ExampleTranslation = "Said before a meal, like 'bon appétit'." },
                        new WordCard { Word = "No hay de qué", Translation = "Не за что", ExampleTranslation = "Response to 'gracias', meaning 'you're welcome'." },
                        new WordCard { Word = "¡Claro que sí!", Translation = "Конечно!", ExampleTranslation = "Expresses enthusiastic agreement." },
                        new WordCard { Word = "Me parece bien", Translation = "Мне кажется хорошо", ExampleTranslation = "Expressing that something seems fine or okay." },
                        new WordCard { Word = "Dale", Translation = "Давай!", ExampleTranslation = "Encouragement, like 'go ahead' or 'let's do it'." },
                        new WordCard { Word = "Ojalá", Translation = "Надеюсь/Будь здоров", ExampleTranslation = "Expresses hope, from Arabic 'God willing'." }
                    }
                }
            }
        };

        var espVocabBuilder = new Course
        {
            Title = "Spanish Vocabulary Builder",
            Description = "Expand your Spanish vocabulary with interactive exercises — matching, fill-in-the-blank, and flashcards.",
            Level = ProficiencyLevel.B1,
            LanguageId = 2,
            OrderIndex = 7,
            Lessons = new List<Lesson>
            {
                new Lesson
                {
                    Title = "Technology & Internet",
                    Description = "Learn technology vocabulary in Spanish.",
                    Type = LessonType.Flashcards,
                    DurationMinutes = 15,
                    OrderIndex = 1,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "El teléfono móvil", Translation = "Мобильный телефон", ExampleSentence = "Necesito cargar mi teléfono.", ExampleTranslation = "Мне нужно зарядить телефон.", Phonetic = "el teh-LEH-foh-no moh-VEEL" },
                        new WordCard { Word = "La contraseña", Translation = "Пароль", ExampleSentence = "¿Cuál es tu contraseña del WiFi?", ExampleTranslation = "Какой пароль от WiFi?", Phonetic = "lah kon-trah-SEH-nyah" },
                        new WordCard { Word = "Descargar", Translation = "Скачать", ExampleSentence = "Puedes descargar la app gratis.", ExampleTranslation = "Можно скачать приложение бесплатно.", Phonetic = "des-kar-GAR" },
                        new WordCard { Word = "La pantalla", Translation = "Экран", ExampleSentence = "La pantalla está rota.", ExampleTranslation = "Экран разбит.", Phonetic = "lah pan-TAH-yah" },
                        new WordCard { Word = "Actualizar", Translation = "Обновить", ExampleSentence = "Debes actualizar tu sistema.", ExampleTranslation = "Тебе нужно обновить систему.", Phonetic = "ak-tua-li-SAR" }
                    }
                },
                new Lesson
                {
                    Title = "Technology Fill in the Blank",
                    Description = "Complete technology-related sentences.",
                    Type = LessonType.FillInBlank,
                    DurationMinutes = 12,
                    OrderIndex = 2,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "Necesito la _ del WiFi para conectarme.", Translation = "contraseña", ExampleSentence = "Necesito la contraseña del WiFi para conectarme.", ExampleTranslation = "Пароль — a secret word or phrase used to gain access." },
                        new WordCard { Word = "Mi _ está rota, necesito uno nuevo.", Translation = "pantalla", ExampleSentence = "Mi pantalla está rota, necesito uno nuevo.", ExampleTranslation = "Экран — the flat surface of a display device." },
                        new WordCard { Word = "Voy a _ la aplicación ahora.", Translation = "descargar", ExampleSentence = "Voy a descargar la aplicación ahora.", ExampleTranslation = "Скачать — to transfer data from one computer system to another." },
                        new WordCard { Word = "Debes _ tu software regularmente.", Translation = "actualizar", ExampleSentence = "Debes actualizar tu software regularmente.", ExampleTranslation = "Обновить — to make something more modern or up to date." }
                    }
                }
            }
        };

        // === FRENCH EXPANDED ===

        var frIntermediate = new Course
        {
            Title = "French Intermediate Grammar",
            Description = "Master essential French grammar concepts — articles, verb conjugations, and sentence structures. A2 level.",
            Level = ProficiencyLevel.A2,
            LanguageId = 3,
            OrderIndex = 8,
            Lessons = new List<Lesson>
            {
                new Lesson
                {
                    Title = "French Articles: Le, La, Les",
                    Description = "Learn when to use definite articles in French.",
                    Type = LessonType.Grammar,
                    DurationMinutes = 20,
                    OrderIndex = 1,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "Le livre", Translation = "Книга (м.р.)", ExampleSentence = "Je lis le livre.", ExampleTranslation = "Я читаю книгу.", Phonetic = "luh leeVR" },
                        new WordCard { Word = "La maison", Translation = "Дом (ж.р.)", ExampleSentence = "La maison est grande.", ExampleTranslation = "Дом большой.", Phonetic = "lah meh-ZON" },
                        new WordCard { Word = "Les enfants", Translation = "Дети", ExampleSentence = "Les enfants jouent dans le parc.", ExampleTranslation = "Дети играют в парке.", Phonetic = "layz ohn-FON" },
                        new WordCard { Word = "L'homme", Translation = "Мужчина", ExampleSentence = "L'homme est grand.", ExampleTranslation = "Мужчина высокий. L' используется перед гласной или немым h.", Phonetic = "lohm" },
                        new WordCard { Word = "La ville", Translation = "Город", ExampleSentence = "Paris est une belle ville.", ExampleTranslation = "Париж — красивый город.", Phonetic = "lah veel" },
                        new WordCard { Word = "Le chat", Translation = "Кошка", ExampleSentence = "Le chat dort sur le canapé.", ExampleTranslation = "Кошка спит на диване.", Phonetic = "luh shah" }
                    }
                },
                new Lesson
                {
                    Title = "French Verb Conjugation",
                    Description = "Practice conjugating common French verbs.",
                    Type = LessonType.FillInBlank,
                    DurationMinutes = 20,
                    OrderIndex = 2,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "Je _ (parler) français.", Translation = "parle", ExampleSentence = "Je parle français.", ExampleTranslation = "Я говорю по-французски. First person singular of 'parler' (to speak)." },
                        new WordCard { Word = "Nous _ (avoir) deux chiens.", Translation = "avons", ExampleSentence = "Nous avons deux chiens.", ExampleTranslation = "У нас две собаки. First person plural of 'avoir' (to have)." },
                        new WordCard { Word = "Tu _ (aller) à l'école?", Translation = "vas", ExampleSentence = "Tu vas à l'école?", ExampleTranslation = "Ты идёшь в школу? Second person singular of 'aller' (to go)." },
                        new WordCard { Word = "Ils _ (manger) de la pizza.", Translation = "mangent", ExampleSentence = "Ils mangent de la pizza.", ExampleTranslation = "Они едят пиццу. Third person plural of 'manger' (to eat)." },
                        new WordCard { Word = "Elle _ (finir) ses devoirs.", Translation = "finit", ExampleSentence = "Elle finit ses devoirs.", ExampleTranslation = "Она заканчивает домашку. Third person singular of 'finir' (to finish)." }
                    }
                },
                new Lesson
                {
                    Title = "French Grammar Quiz",
                    Description = "Test your knowledge of French grammar concepts.",
                    Type = LessonType.Quiz,
                    DurationMinutes = 12,
                    OrderIndex = 3,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "Which article is correct for 'maison' (house)?", Translation = "La", ExampleSentence = null, ExampleTranslation = "'Maison' is feminine, so use 'la'.", Distractors = "Le|Les|L'" },
                        new WordCard { Word = "What is 'parler' in 'Je ___ français'?", Translation = "parle", ExampleSentence = null, ExampleTranslation = "First person singular present tense of 'parler' = 'parle'.", Distractors = "parlons|parlent|parlez" },
                        new WordCard { Word = "Which article for 'enfants' (children)?", Translation = "Les", ExampleSentence = null, ExampleTranslation = "'Les' is the plural definite article for all genders.", Distractors = "Le|La|L'" },
                        new WordCard { Word = "What does 'Nous avons' mean?", Translation = "Мы имеем/У нас есть", ExampleSentence = null, ExampleTranslation = "'Avons' is the first person plural of 'avoir' (to have).", Distractors = "Мы идём|Мы говорим|Мы знаем" },
                        new WordCard { Word = "Choose correct: 'Il ___ au travail'", Translation = "va", ExampleSentence = null, ExampleTranslation = "'Va' is the third person singular of 'aller' (to go).", Distractors = "vas|vais|vont" }
                    }
                }
            }
        };

        var frVocabBuilder = new Course
        {
            Title = "French Vocabulary Builder",
            Description = "Expand your French vocabulary with interactive exercises. B1 level.",
            Level = ProficiencyLevel.B1,
            LanguageId = 3,
            OrderIndex = 9,
            Lessons = new List<Lesson>
            {
                new Lesson
                {
                    Title = "French at the Workplace",
                    Description = "Essential vocabulary for professional settings in French.",
                    Type = LessonType.Flashcards,
                    DurationMinutes = 15,
                    OrderIndex = 1,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "La réunion", Translation = "Встреча/Совещание", ExampleSentence = "La réunion commence à neuf heures.", ExampleTranslation = "Совещание начинается в девять часов.", Phonetic = "lah ray-oo-NYON" },
                        new WordCard { Word = "Le collègue", Translation = "Коллега", ExampleSentence = "Mon collègue est très sympathique.", ExampleTranslation = "Мой коллега очень симпатичный.", Phonetic = "luh koh-LEG" },
                        new WordCard { Word = "Le dossier", Translation = "Дело/Папка", ExampleSentence = "J'ai préparé le dossier pour la réunion.", ExampleTranslation = "Я подготовил дело для совещания.", Phonetic = "luh doh-SYAY" },
                        new WordCard { Word = "La deadline", Translation = "Крайний срок", ExampleSentence = "La deadline est vendredi.", ExampleTranslation = "Крайний срок — пятница.", Phonetic = "lah DED-layn" },
                        new WordCard { Word = "Le budget", Translation = "Бюджет", ExampleSentence = "Le budget est limité.", ExampleTranslation = "Бюджет ограничен.", Phonetic = "luh boo-DJAY" }
                    }
                },
                new Lesson
                {
                    Title = "Workplace French Matching",
                    Description = "Match French workplace terms with their translations.",
                    Type = LessonType.Matching,
                    DurationMinutes = 10,
                    OrderIndex = 2,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "Le salaire", Translation = "Зарплата", ExampleTranslation = "The money received regularly for work." },
                        new WordCard { Word = "L'entretien", Translation = "Собеседование", ExampleTranslation = "A formal meeting to discuss employment." },
                        new WordCard { Word = "Le congé", Translation = "Отпуск", ExampleTranslation = "Time away from work." },
                        new WordCard { Word = "La promotion", Translation = "Повышение", ExampleTranslation = "Advancement to a higher position." },
                        new WordCard { Word = "Le diplôme", Translation = "Диплом", ExampleTranslation = "An official document of achievement." }
                    }
                }
            }
        };

        // === GERMAN EXPANDED ===

        var deGrammar = new Course
        {
            Title = "German Grammar Basics",
            Description = "Learn the fundamental grammar rules of German — cases, articles, and sentence structure. A2 level.",
            Level = ProficiencyLevel.A2,
            LanguageId = 4,
            OrderIndex = 10,
            Lessons = new List<Lesson>
            {
                new Lesson
                {
                    Title = "German Cases: Nominativ & Akkusativ",
                    Description = "Learn the first two German grammatical cases.",
                    Type = LessonType.Grammar,
                    DurationMinutes = 20,
                    OrderIndex = 1,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "Der Mann", Translation = "Мужчина (ном.)", ExampleSentence = "Der Mann liest ein Buch.", ExampleTranslation = "Мужчина читает книгу.", Phonetic = "dehr mahn" },
                        new WordCard { Word = "Den Mann", Translation = "Мужчину (акк.)", ExampleSentence = "Ich sehe den Mann.", ExampleTranslation = "Я вижу мужчину.", Phonetic = "dehn mahn" },
                        new WordCard { Word = "Die Frau", Translation = "Женщина (ном.)", ExampleSentence = "Die Frau singt ein Lied.", ExampleTranslation = "Женщина поёт песню.", Phonetic = "dee frow" },
                        new WordCard { Word = "Die Frau", Translation = "Женщину (акк.)", ExampleSentence = "Ich kenne die Frau.", ExampleTranslation = "Я знаю эту женщину.", Phonetic = "dee frow" },
                        new WordCard { Word = "Das Kind", Translation = "Ребёнок (ном.)", ExampleSentence = "Das Kind spielt im Garten.", ExampleTranslation = "Ребёнок играет в саду.", Phonetic = "dahs kint" },
                        new WordCard { Word = "Das Kind", Translation = "Ребёнка (акк.)", ExampleSentence = "Ich liebe das Kind.", ExampleTranslation = "Я люблю этого ребёнка.", Phonetic = "dahs kint" }
                    }
                },
                new Lesson
                {
                    Title = "German Cases Quiz",
                    Description = "Test your understanding of German cases.",
                    Type = LessonType.Quiz,
                    DurationMinutes = 12,
                    OrderIndex = 2,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "What case is the subject of a sentence?", Translation = "Nominativ", ExampleSentence = null, ExampleTranslation = "The nominative case is used for the subject — who/what performs the action.", Distractors = "Akkusativ|Dativ|Genitiv" },
                        new WordCard { Word = "'Ich sehe ___ Mann' — which form?", Translation = "den", ExampleSentence = null, ExampleTranslation = "After 'sehen' (to see), the noun takes the accusative case.", Distractors = "der|dem|des" },
                        new WordCard { Word = "Which is correct: 'Der Hund bellt ___ Katze'?", Translation = "die", ExampleSentence = null, ExampleTranslation = "In Nominativ, 'die' is used for feminine nouns.", Distractors = "der|dem|den" },
                        new WordCard { Word = "'Das ist ___ Buch' — which article?", Translation = "ein", ExampleSentence = null, ExampleTranslation = "In Akkusativ neuter: 'ein' stays the same.", Distractors = "eine|einem|eines" },
                        new WordCard { Word = "Accusative case changes which articles?", Translation = "der → den", ExampleSentence = null, ExampleTranslation = "Only 'der' changes to 'den' in the accusative case.", Distractors = "die → den|das → den|die → dem" }
                    }
                },
                new Lesson
                {
                    Title = "German Vocabulary Matching",
                    Description = "Match German words with their Russian translations.",
                    Type = LessonType.Matching,
                    DurationMinutes = 12,
                    OrderIndex = 3,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "Der Spiegel", Translation = "Зеркало", ExampleTranslation = "A reflective surface." },
                        new WordCard { Word = "Die Brücke", Translation = "Мост", ExampleTranslation = "A structure spanning a river or road." },
                        new WordCard { Word = "Der Kühlschrank", Translation = "Холодильник", ExampleTranslation = "An appliance for keeping food cold." },
                        new WordCard { Word = "Die Straße", Translation = "Улица", ExampleTranslation = "A public road in a city or town." },
                        new WordCard { Word = "Der Regenschirm", Translation = "Зонтик", ExampleTranslation = "Protection from rain." },
                        new WordCard { Word = "Die Uhr", Translation = "Часы", ExampleTranslation = "A device for telling time." }
                    }
                }
            }
        };

        var deDailyLife = new Course
        {
            Title = "German Daily Life",
            Description = "Learn vocabulary and phrases for everyday German life — shopping, cooking, and more. A2-B1 level.",
            Level = ProficiencyLevel.B1,
            LanguageId = 4,
            OrderIndex = 11,
            Lessons = new List<Lesson>
            {
                new Lesson
                {
                    Title = "At the Supermarket",
                    Description = "Essential German vocabulary for grocery shopping.",
                    Type = LessonType.Flashcards,
                    DurationMinutes = 15,
                    OrderIndex = 1,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "Der Einkaufswagen", Translation = "Тележка", ExampleSentence = "Ich brauche einen Einkaufswagen.", ExampleTranslation = "Мне нужна тележка.", Phonetic = "dryn EYE-nkowf-ven-gn" },
                        new WordCard { Word = "Die Kasse", Translation = "Касса", ExampleSentence = "An der Kasse bitte.", ExampleTranslation = "У кассы, пожалуйста.", Phonetic = "dee KAH-seh" },
                        new WordCard { Word = "Das Gemüse", Translation = "Овощи", ExampleSentence = "Frisches Gemüse, bitte.", ExampleTranslation = "Свежие овощи, пожалуйста.", Phonetic = "dahs geh-MUE-ze" },
                        new WordCard { Word = "Die Milch", Translation = "Молоко", ExampleSentence = "Haben Sie fettarme Milch?", ExampleTranslation = "У вас есть молоко с низкой жирностью?", Phonetic = "dee milsh" },
                        new WordCard { Word = "Das Brot", Translation = "Хлеб", ExampleSentence = "Ein frisches Brot, bitte.", ExampleTranslation = "Свежий хлеб, пожалуйста.", Phonetic = "dahs broht" },
                        new WordCard { Word = "Bezahlen", Translation = "Оплатить", ExampleSentence = "Kann ich mit Karte bezahlen?", ExampleTranslation = "Можно оплатить картой?", Phonetic = "beh-TSAH-len" }
                    }
                },
                new Lesson
                {
                    Title = "Supermarket Fill in the Blank",
                    Description = "Complete sentences about shopping in German.",
                    Type = LessonType.FillInBlank,
                    DurationMinutes = 12,
                    OrderIndex = 2,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "Ich brauche einen _ für die Milch.", Translation = "Einkaufswagen", ExampleSentence = "Ich brauche einen Einkaufswagen für die Milch.", ExampleTranslation = "Тележка — a shopping cart in a supermarket." },
                        new WordCard { Word = "Kann ich mit Karte _?", Translation = "bezahlen", ExampleSentence = "Kann ich mit Karte bezahlen?", ExampleTranslation = "Оплатить — to pay for something." },
                        new WordCard { Word = "Ich möchte _ Gemüse kaufen.", Translation = "frisches", ExampleSentence = "Ich möchte frisches Gemüse kaufen.", ExampleTranslation = "Свежие — newly made or obtained, not stale." },
                        new WordCard { Word = "An der _ bitte.", Translation = "Kasse", ExampleSentence = "An der Kasse bitte.", ExampleTranslation = "Касса — the checkout area of a store." }
                    }
                },
                new Lesson
                {
                    Title = "German Shopping Quiz",
                    Description = "Test your knowledge of German supermarket vocabulary.",
                    Type = LessonType.Quiz,
                    DurationMinutes = 10,
                    OrderIndex = 3,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "What is 'Der Einkaufswagen'?", Translation = "Тележка (для покупок)", ExampleSentence = null, ExampleTranslation = "'Einkaufswagen' literally means 'shopping wagon'.", Distractors = "Корзина|Касса|Холодильник" },
                        new WordCard { Word = "How do you say 'to pay' in German?", Translation = "Bezahlen", ExampleSentence = null, ExampleTranslation = "'Bezahlen' means to pay, 'kaufen' means to buy.", Distractors = "Kaufen|Essen|Trinken" },
                        new WordCard { Word = "'Das Gemüse' refers to:", Translation = "Овощи", ExampleSentence = null, ExampleTranslation = "'Gemüse' = vegetables, 'Obst' = fruits.", Distractors = "Фрукты|Мясо|Молоко" },
                        new WordCard { Word = "Where do you pay at a supermarket?", Translation = "An der Kasse", ExampleSentence = null, ExampleTranslation = "'Kasse' is the checkout or cash register.", Distractors = "Im Regal|An der Tür|Im Laden" },
                        new WordCard { Word = "'Frisch' means:", Translation = "Свежий", ExampleSentence = null, ExampleTranslation = "'Frisch' = fresh, 'fettarm' = low-fat.", Distractors = "Горячий|Холодный|Сладкий" }
                    }
                }
            }
        };

        // === JAPANESE EXPANDED ===

        var jaHiragana = new Course
        {
            Title = "Japanese Hiragana & Katakana",
            Description = "Learn to read and write the Japanese writing systems — Hiragana and Katakana. Essential for beginners.",
            Level = ProficiencyLevel.A1,
            LanguageId = 5,
            OrderIndex = 12,
            Lessons = new List<Lesson>
            {
                new Lesson
                {
                    Title = "Hiragana Basics: Vowels & K-row",
                    Description = "Learn the first set of Hiragana characters.",
                    Type = LessonType.Flashcards,
                    DurationMinutes = 20,
                    OrderIndex = 1,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "あ (a)", Translation = "А", ExampleSentence = "あさ (asa) = утро", ExampleTranslation = "Первая гласная буква хираганы.", Phonetic = "ah" },
                        new WordCard { Word = "い (i)", Translation = "И", ExampleSentence = "いぬ (inu) = собака", ExampleTranslation = "Вторая гласная буква хираганы.", Phonetic = "ee" },
                        new WordCard { Word = "う (u)", Translation = "У", ExampleSentence = "うみ (umi) = море", ExampleTranslation = "Третья гласная буква хираганы.", Phonetic = "oo" },
                        new WordCard { Word = "え (e)", Translation = "Э", ExampleSentence = "えき (eki) = станция", ExampleTranslation = "Четвёртая гласная буква хираганы.", Phonetic = "eh" },
                        new WordCard { Word = "お (o)", Translation = "О", ExampleSentence = "おかね (okane) = деньги", ExampleTranslation = "Пятая гласная буква хираганы.", Phonetic = "oh" },
                        new WordCard { Word = "か (ka)", Translation = "Ка", ExampleSentence = "かみ (kami) = бумага/бог", ExampleTranslation = "Первая буква ряда «К».", Phonetic = "kah" },
                        new WordCard { Word = "き (ki)", Translation = "Ки", ExampleSentence = "きもの (kimono) = кимоно", ExampleTranslation = "Вторая буква ряда «К».", Phonetic = "kee" },
                        new WordCard { Word = "く (ku)", Translation = "Ку", ExampleSentence = "くに (kuni) = страна", ExampleTranslation = "Третья буква ряда «К».", Phonetic = "koo" },
                        new WordCard { Word = "け (ke)", Translation = "Кэ", ExampleSentence = "けしき (keshiki) = пейзаж", ExampleTranslation = "Четвёртая буква ряда «К».", Phonetic = "keh" },
                        new WordCard { Word = "こ (ko)", Translation = "Ко", ExampleSentence = "こども (kodomo) = ребёнок", ExampleTranslation = "Пятая буква ряда «К».", Phonetic = "koh" }
                    }
                },
                new Lesson
                {
                    Title = "Hiragana Matching",
                    Description = "Match Hiragana characters with their readings.",
                    Type = LessonType.Matching,
                    DurationMinutes = 15,
                    OrderIndex = 2,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "さ (sa)", Translation = "Са", ExampleTranslation = "Third row, first character." },
                        new WordCard { Word = "し (shi)", Translation = "Си", ExampleTranslation = "Third row, second character." },
                        new WordCard { Word = "す (su)", Translation = "Су", ExampleTranslation = "Third row, third character." },
                        new WordCard { Word = "せ (se)", Translation = "Сэ", ExampleTranslation = "Third row, fourth character." },
                        new WordCard { Word = "そ (so)", Translation = "Со", ExampleTranslation = "Third row, fifth character." },
                        new WordCard { Word = "た (ta)", Translation = "Та", ExampleTranslation = "Fourth row, first character." }
                    }
                },
                new Lesson
                {
                    Title = "Hiragana Quiz",
                    Description = "Test your knowledge of Hiragana characters.",
                    Type = LessonType.Quiz,
                    DurationMinutes = 10,
                    OrderIndex = 3,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "What sound does 'か' represent?", Translation = "Ka", ExampleSentence = null, ExampleTranslation = "か is the first character in the Ka-row of Hiragana.", Distractors = "Ki|Ku|Ke|Ko" },
                        new WordCard { Word = "What is 'す' in Romaji?", Translation = "Su", ExampleSentence = null, ExampleTranslation = "す is the third character in the Sa-row.", Distractors = "Sa|Shi|Se|So" },
                        new WordCard { Word = "How many vowels are in basic Hiragana?", Translation = "5 (a, i, u, e, o)", ExampleSentence = null, ExampleTranslation = "Japanese has five vowel sounds: あいうえお.", Distractors = "3|4|6|7" },
                        new WordCard { Word = "What does 'くに (kuni)' mean?", Translation = "Страна", ExampleSentence = null, ExampleTranslation = "くに means 'country' or 'nation'.", Distractors = "Город|Дом|Море" },
                        new WordCard { Word = "Which is a Hiragana character?", Translation = "あ", ExampleSentence = null, ExampleTranslation = "カ is Katakana, ん is also Hiragana but あ is the most basic.", Distractors = "A|カ|ン" }
                    }
                }
            }
        };

        var jaEveryday = new Course
        {
            Title = "Japanese Everyday Phrases",
            Description = "Learn essential Japanese phrases for daily life — at restaurants, shops, and on the street. A1-A2 level.",
            Level = ProficiencyLevel.A2,
            LanguageId = 5,
            OrderIndex = 13,
            Lessons = new List<Lesson>
            {
                new Lesson
                {
                    Title = "At a Restaurant",
                    Description = "Essential Japanese phrases for ordering food.",
                    Type = LessonType.Flashcards,
                    DurationMinutes = 15,
                    OrderIndex = 1,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "いらっしゃいませ (Irasshaimase)", Translation = "Добро пожаловать!", ExampleSentence = "Used by staff when a customer enters.", ExampleTranslation = "Приветствие персонала при входе гостя.", Phonetic = "i-ra-s-shai-ma-se" },
                        new WordCard { Word = "メニュー (Menyuu)", Translation = "Меню", ExampleSentence = "メニューをお願いします。", ExampleTranslation = "Меню, пожалуйста.", Phonetic = "me-nyuu" },
                        new WordCard { Word = "これをください (Kore wo kudasai)", Translation = "Это, пожалуйста", ExampleSentence = "これをください。", ExampleTranslation = "Я хочу заказать это.", Phonetic = "ko-re wo ku-da-sa-i" },
                        new WordCard { Word = "お会計 (Okaikei)", Translation = "Счёт", ExampleSentence = "お会計をお願いします。", ExampleTranslation = "Счёт, пожалуйста.", Phonetic = "o-kai-kei" },
                        new WordCard { Word = "おいしい (Oishii)", Translation = "Вкусный", ExampleSentence = "このラーメンはおいしいです！", ExampleTranslation = "Эти рамен очень вкусные!", Phonetic = "oi-shii" },
                        new WordCard { Word = "もう一度 (Mou ichido)", Translation = "Ещё раз", ExampleSentence = "もう一度お願いします。", ExampleTranslation = "Ещё раз, пожалуйста.", Phonetic = "mou i-chi-do" }
                    }
                },
                new Lesson
                {
                    Title = "Japanese Listening Practice",
                    Description = "Listen and identify common Japanese words and phrases.",
                    Type = LessonType.Listening,
                    DurationMinutes = 15,
                    OrderIndex = 2,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "おはようございます", Translation = "Доброе утро", ExampleTranslation = "Polite morning greeting." },
                        new WordCard { Word = "ありがとうございます", Translation = "Большое спасибо", ExampleTranslation = "Polite way to express gratitude." },
                        new WordCard { Word = "すみません", Translation = "Извините", ExampleTranslation = "Used to apologize or get someone's attention." },
                        new WordCard { Word = "いただきます", Translation = "Приятного аппетита", ExampleTranslation = "Said before eating a meal." },
                        new WordCard { Word = "ごちそうさまでした", Translation = "Спасибо за еду", ExampleTranslation = "Said after eating a meal." }
                    }
                },
                new Lesson
                {
                    Title = "Japanese Restaurant Quiz",
                    Description = "Test your knowledge of Japanese restaurant phrases.",
                    Type = LessonType.Quiz,
                    DurationMinutes = 10,
                    OrderIndex = 3,
                    WordCards = new List<WordCard>
                    {
                        new WordCard { Word = "What does 'いらっしゃいませ' mean?", Translation = "Добро пожаловать", ExampleSentence = null, ExampleTranslation = "Standard greeting by restaurant staff in Japan.", Distractors = "Извините|Спасибо|Прощайте" },
                        new WordCard { Word = "'おいしい' means:", Translation = "Вкусный", ExampleSentence = null, ExampleTranslation = "'Oishii' is used to describe delicious food.", Distractors = "Горячий|Холодный|Дорогой" },
                        new WordCard { Word = "What do you say before eating in Japan?", Translation = "いただきます", ExampleSentence = null, ExampleTranslation = "It means 'I humbly receive this meal' — a sign of gratitude.", Distractors = "ごちそうさま|すみません|おはよう" },
                        new WordCard { Word = "'お会計' refers to:", Translation = "Счёт (в ресторане)", ExampleSentence = null, ExampleTranslation = "'Okaikei' = the bill at a restaurant.", Distractors = "Меню|Еда|Вход" },
                        new WordCard { Word = "How do you ask for something in Japanese?", Translation = "これをください", ExampleSentence = null, ExampleTranslation = "'Kore wo kudasai' = 'This one, please.'", Distractors = "それを食べます|あそこに行きます" }
                    }
                }
            }
        };

        db.Courses.AddRange(
            engBeginner, engGrammar, engAdvanced, engListening, engVocabBuilder,
            espTourist, espIntermediate, espDailyConversations, espVocabBuilder,
            frBeginner, frIntermediate, frVocabBuilder,
            deTravel, deGrammar, deDailyLife,
            jaBeginner, jaHiragana, jaEveryday
        );

        db.UserCourseEnrollments.AddRange(
            new UserCourseEnrollment { UserId = user1.Id, CourseId = 1, CompletedLessons = 3 },
            new UserCourseEnrollment { UserId = user1.Id, CourseId = 4, CompletedLessons = 1 },
            new UserCourseEnrollment { UserId = user1.Id, CourseId = 8, CompletedLessons = 2 },
            new UserCourseEnrollment { UserId = user2.Id, CourseId = 2, CompletedLessons = 2 },
            new UserCourseEnrollment { UserId = user2.Id, CourseId = 6, CompletedLessons = 1 },
            new UserCourseEnrollment { UserId = admin.Id, CourseId = 1, CompletedLessons = 5 },
            new UserCourseEnrollment { UserId = admin.Id, CourseId = 10, CompletedLessons = 2 }
        );

        await db.SaveChangesAsync();

        var now = DateTime.UtcNow;

        db.UserLessonProgresses.AddRange(
            new UserLessonProgress { UserId = user1.Id, LessonId = engBeginner.Lessons.ElementAt(0).Id, IsCompleted = true, Score = 85, CompletedAt = now.AddDays(-5) },
            new UserLessonProgress { UserId = user1.Id, LessonId = engBeginner.Lessons.ElementAt(1).Id, IsCompleted = true, Score = 90, CompletedAt = now.AddDays(-4) },
            new UserLessonProgress { UserId = user1.Id, LessonId = engBeginner.Lessons.ElementAt(2).Id, IsCompleted = true, Score = 75, CompletedAt = now.AddDays(-3) },
            new UserLessonProgress { UserId = user1.Id, LessonId = engListening.Lessons.ElementAt(0).Id, IsCompleted = true, Score = 80, CompletedAt = now.AddDays(-2) },
            new UserLessonProgress { UserId = user1.Id, LessonId = espDailyConversations.Lessons.ElementAt(0).Id, IsCompleted = true, Score = 90, CompletedAt = now.AddDays(-1) },
            new UserLessonProgress { UserId = user1.Id, LessonId = espDailyConversations.Lessons.ElementAt(1).Id, IsCompleted = true, Score = 70, CompletedAt = now },
            new UserLessonProgress { UserId = user2.Id, LessonId = engGrammar.Lessons.ElementAt(0).Id, IsCompleted = true, Score = 95, CompletedAt = now.AddDays(-3) },
            new UserLessonProgress { UserId = user2.Id, LessonId = engGrammar.Lessons.ElementAt(1).Id, IsCompleted = true, Score = 80, CompletedAt = now.AddDays(-1) },
            new UserLessonProgress { UserId = user2.Id, LessonId = espTourist.Lessons.ElementAt(0).Id, IsCompleted = true, Score = 88, CompletedAt = now.AddDays(-2) },
            new UserLessonProgress { UserId = admin.Id, LessonId = engBeginner.Lessons.ElementAt(0).Id, IsCompleted = true, Score = 95, CompletedAt = now.AddDays(-6) },
            new UserLessonProgress { UserId = admin.Id, LessonId = engBeginner.Lessons.ElementAt(1).Id, IsCompleted = true, Score = 100, CompletedAt = now.AddDays(-5) },
            new UserLessonProgress { UserId = admin.Id, LessonId = engBeginner.Lessons.ElementAt(2).Id, IsCompleted = true, Score = 90, CompletedAt = now.AddDays(-4) },
            new UserLessonProgress { UserId = admin.Id, LessonId = engBeginner.Lessons.ElementAt(3).Id, IsCompleted = true, Score = 85, CompletedAt = now.AddDays(-3) },
            new UserLessonProgress { UserId = admin.Id, LessonId = engBeginner.Lessons.ElementAt(4).Id, IsCompleted = true, Score = 80, CompletedAt = now.AddDays(-2) },
            new UserLessonProgress { UserId = admin.Id, LessonId = frBeginner.Lessons.ElementAt(0).Id, IsCompleted = true, Score = 78, CompletedAt = now.AddDays(-1) },
            new UserLessonProgress { UserId = admin.Id, LessonId = frBeginner.Lessons.ElementAt(1).Id, IsCompleted = true, Score = 82, CompletedAt = now }
        );

        var allEnrolledWordCards = await db.WordCards
            .Where(w => w.Lesson.CourseId == 1 || w.Lesson.CourseId == 4 || w.Lesson.CourseId == 8
                || w.Lesson.CourseId == 2 || w.Lesson.CourseId == 6 || w.Lesson.CourseId == 10)
            .Include(w => w.Lesson)
            .ToListAsync();

        foreach (var card in allEnrolledWordCards)
        {
            var userIds = card.Lesson.CourseId switch
            {
                1 or 4 or 8 => new[] { user1.Id },
                2 or 6 => new[] { user2.Id },
                10 => new[] { admin.Id },
                _ => Array.Empty<int>()
            };

            foreach (var uid in userIds)
            {
                db.UserWordProgresses.Add(new UserWordProgress
                {
                    UserId = uid,
                    WordCardId = card.Id,
                    CorrectCount = Random.Shared.Next(0, 5),
                    IncorrectCount = Random.Shared.Next(0, 2),
                    SRSLevel = Random.Shared.Next(0, 4),
                    NextReviewAt = now.AddHours(-Random.Shared.Next(0, 24)),
                    LastReviewedAt = now.AddHours(-Random.Shared.Next(0, 48))
                });
            }
        }

        await db.SaveChangesAsync();
    }
}
