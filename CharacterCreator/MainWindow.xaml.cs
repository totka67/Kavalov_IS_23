using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
namespace CharacterCreator
{
    public partial class MainWindow : Window
    {
        private int maxSkillPoints = 10;
        private int remainingSkillPoints;
        private Dictionary<CheckBox, int> skillCosts = new Dictionary<CheckBox, int>();

        public MainWindow()
        {
            InitializeComponent();
            InitializeSkillCosts();
            remainingSkillPoints = maxSkillPoints;
            UpdateSkillPoints();
        }

        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            // Получаем имя
            string name = NameTextBox.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите имя персонажа!",
               "Ошибка",
                MessageBoxButton.OK,
               MessageBoxImage.Warning);
                return;
            }
            // Определяем класс
            string characterClass = GetSelectedClass();
            // Получаем выбранные навыки
            List<string> skills = GetSelectedSkills();
            // Формируем результат
            string result = $"=== Персонаж создан ===\n\n";
            result += $"Имя: {name}\n";
            result += $"Класс: {characterClass}\n\n";

            if (skills.Count > 0)
            {
                result += "Навыки:\n";
                foreach (string skill in skills)
                {
                    result += $" • {skill}\n";
                }
            }
            else
            {
                result += "Навыки: не выбраны\n";
            }
            ResultTextBlock.Text = result;
        }
        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            // Очищаем имя
            NameTextBox.Text = string.Empty;
            // Сбрасываем класс на первый
            WarriorRadio.IsChecked = true;
            // Снимаем все галочки с навыков
            SmithingCheck.IsChecked = false;
            AlchemyCheck.IsChecked = false;
            PotionCheck.IsChecked = false;
            LockpickCheck.IsChecked = false;
            StealthCheck.IsChecked = false;
            // Очищаем результат
            ResultTextBlock.Text = string.Empty;
            remainingSkillPoints = maxSkillPoints;
            UpdateSkillPoints();
        }
        private void RandomButton_Click(object sender, RoutedEventArgs e)
        {
            Random random = new Random();
            // Случайное имя
            string[] names = {"Антонина","Акулина","Армата","Арматура","Агуша","Акула", "Гомоголик", "Маркиз де Генерат","Афина","Абоба","Алабама","Антиохия","Апоп","Афиг","Аффтар","Агитпроп","Анальгин","Аввакум","Автопром","Акакий","Аркаша","Белка","Балка","Балда","Бред","Бомж","Беда","Бовдур","Бобёр","Банкрот","Бармаглот","Бармалей","Бормотун","Бормотуха","Бермята","Балалайка","Велимир","Весемир","Волемир","Валидол","Вампир","Варлам","Варвар","Водка","Вертухай","Верблюд","Вонюша","Гусь","Гей","Горлан","Говнарь","Говноед","Галка","Глотка","Горын","Гундяй","Гундей","Гундос","Гагарин","Герасим","Геракл","Горелюб","Гомосек","Дубина","Добрыня","Давалка","Добыча","Дурка","Дурень","Дурак","Дуралей","Даздраперма","Даздрасмыгда","Дрищь","Дрищемир","Дристан","Дристун","Дристятя","Долбоёб","Ебун","Ебака","Емельян","Епифан","Евпатий","Евстафий","Елизалина","Евпраксия","Евпочя","Еврей","Ерыжка","Елоза","Ендова","Епанча","Ебло","Енка","Ёлка","Жало","Жаба","Жопа","Жучка","Жалейка","Жърчик","Жиряк","Жирун","Жируха","Жиробас","Жиган","Жигало","Жулик","Жид","Жидята","Жидислав","Жидослав","Зек","Зона","Залупа","Заря","Заем","Заёб","Заебун","Икота","Иривика","Йагупоп","Капут","Компот","Калека","Калуга","Коммуняка","Калинка","Клюква","Комдив","Компромат","Капитон","Капитан","Колыван","Колдина","Колонок","Колобок","Колоброд","Колыма","Коминтерн","Карьера","Калиелия","Конституция","Касабланка","Капибара","Кавалерия","Козёл","Козлина","Козолуп","Калаш","Кудряш","Кучеряш","Кудеяр","Коловрат","Кочкодан","Карачун","Канабис","Канада","Кряква","Куряка","Курлыка","Калка","Калька","Кулебяка","Кирдык","Кулак","Кулан","Кувалда","Клим","Клин","Крым","Крест","Криворук","Кривохуй","Кривожоп","Любомир","Люля","Любава","Любэ","Любас","Людота","Ленин","Лох","Лохудра","Лошара","Лосяш","Лейка","Летка","Лелека","Лаванда","Лавэха","Лавандос","Лопух","Лесбуха","Лесбина","Лысуха","Лось","Маланья","Малафья","Атомули Ядалато", "Накосика Сукасена", "Ятасука Накомоде", "Мояхата Сыровата", "Комухари Комусиси", "Комуто Херовато", "Томимо Токосо", "Толисику Толикаку", "Херанука Пороялю", "Тояма Токанава", "Ясука Такая", "Совсейдури Охерачу", "Ручищито Ширехари", "Стояна Ракова", "Лежана Раздвиногова", "Вынька Мелоч", "Бздашек Западловский", "Сри Бестреску", "Мацал Кошек", "Мыкола Заяицкий", "Жарь-Лук де Блюю", "Оливье-Жюй да Глотай", "Спиро Наполнасракис", "Танос Слюнидополу", "Ганс Трахенбюргер", "Хельга Шлюхер", "Маразмус Нолемоций", "Оридо Пота", "Поджог Сараев", "Ушат Помоев", "Рекорд Надоев", "Гарем Плейбоев", "Рулон Обоев", "Бидон Отстоев", "Букет Левкоев", "Залог Успехов", "Захват Покоев", "Иблан Хуев", "Исход Евреев", "Исход Изгоев", "Камаз Отбросов", "Набег Сипаев", "Налог Сдоходов", "Обвал Забоев", "Отлов Приматов", "Отряд Ковбоев", "Парад Уродов", "Побег Дебилов", "Побег Злодеев", "Подрыв Устоев", "Подшум Прибоев", "Полив Побегов", "Разбор Полётов", "Развод Супругов", "Разгон Пикетов", "Разгул Маньяков", "Распил Самшитов", "Удел Плебеев", "Улов Hалимов", "Газон Засеян", "Вагон Опохмелян", "Огого Добегулия", "Гиви Набздел", "Гвозди Заржавели","Меланья","Меланист","Металлист","Мефодий","Мефедрон","Метамфетамин","Мудель","Мудила","Мудлон","Мудос","Мудозвон","Мизантроп","Мужлан","Мудлет","Матрос","Мизгирь","Малка","Малаша","Малафья","Матрёна","Матрёшка","Магадан","Нечуй","Начдив","Наган","Никифор","Никодим","Невредим","Натрезим","Недосып","Недобор","Недосол","Недотрах","Недобиток","Невежда","Невежа","Неряха","Невротик","Ольгерд","Орун","Орёл","Олень",
            "Остолоп","Орало","Опахало","Октябрина","Обама","Обком","Путин","Путята","Папик","Паблик","Пахом","Паук","Паукан","Потап","Потоп","Подкоп","Прораб","Протокол","Протопоп","Пердун","Петрос","Пивас","Пидорас","Паровоз","Передоз","Парамон","Патефон","Патиссон","Постулат","Пыня","Пеня","Пенис","Петух","Пидорок","Пачка","Получка","Подачка","Паскуда","Петушка","Петрушка","Перина","Пелерина","Пингвина","Пропаганда","Попадья","Плут","Пучай","Пиздюк","Пиздец","Пиздос","Пукан","Полкан","Пацан","Пацак","Первак","Подлец","Пономарь","Пепелац","Попадос","Пепяка","Перебендя","Перебор","Педобир","Рыба","Рубка","Рулька","Репка","Рыло","Рожа","Ряха","Ряса","Ряба","Рында","Рубаха","Рабыня","Рубль","Сила","Сучка","Спешка","Стачка","Скачка","Скалка","Сиська","Сосалка","Скопа","Стопа","Строфа","Сарон","Саурон","Сарония","Самоирония","Сковородка","Сиволап","Самиздат","Сабзиро","Спрут","Смерд","Смердун","Смердята","Смердятя","Стабба","Сракотан","Скипидар","Скорпион","Сорокопут","Совок","Скрепа","Срачка","Самара","Срамота","Трап","Талант","Третьяк","Тарелка","Торунь","Теребонька","Теребовля","Трах","Трахун","Трахоёб","Траходром","Урка","Утка","Уборка","Утырок","Филька","Федул","Федерал","Федераст","Филоклет",
            "Фембой","Фимоз","Федора","Файфура","Фофыга","Фофудья","Хер","Хуй","Хрен","Харя","Хрюша","Хрюшка","Хрюндель","Хован","Хапуга","Христос","Христофор","Холуй","Хуйло","Хиросима","Хуцпа","Хулина","Хопёр","Херобрин","Цианид","Чурка","Чукча","Чоппа","Чайка","Чертяка","Чубакка","Чиркаш","Четвертак","Шобла","Шляпа","Шаляпа","Шаляпин","Ширяга","Ширинка","Шершняга","Шеренга","Шенген","Шняга","Шлюха","Шлёндра","Шалава","Штука","Шутка","Щука","Щачло","Юша","Юшка","Юмна","Юрод","Язь","Ябун","Ябака","Япончик","Ябало","Ягайло","Яга","Яромир","Яродуб","Яроблуд","Яроёб","Ядозуб","Яндекс","Якуб","Яквадрат","Ядебил","Январь","Ягуар",
            "Артур","Мерлин","Леголас","Арагорн","Гэндальф","Торин","Боромир","Фарамир"
            };
            NameTextBox.Text =
           names[random.Next(names.Length)];
            // Случайный класс
            RadioButton[] classRadios = { WarriorRadio, MageRadio, ArcherRadio, RogueRadio };

            classRadios[random.Next(classRadios.Length)].IsChecked = true;
            // Случайные навыки (от 1 до 3)
            CheckBox[] skillChecks =
            {
            SmithingCheck,
            AlchemyCheck,
            PotionCheck,
            LockpickCheck,
            StealthCheck
            };
            // только доступные навыки
            var availableSkills = skillChecks.Where(c => c.IsEnabled && skillCosts[c] <= remainingSkillPoints).ToList();

            // Сначала сбрасываем все
            foreach (var check in skillChecks)
                check.IsChecked = false;

            int skillCount = random.Next(1, availableSkills.Count + 1);
            var shuffled = availableSkills.OrderBy(x => random.Next()).ToList();

            foreach (var check in shuffled)
            {
                if (skillCosts[check] <= remainingSkillPoints)
                {
                    check.IsChecked = true;
                }
            }

            UpdateSkillPoints();
        }
        private string GetSelectedClass()
        {
            if (WarriorRadio.IsChecked == true) return
           "Воин";
            if (MageRadio.IsChecked == true) return "Маг";
            if (ArcherRadio.IsChecked == true) return
           "Лучник";
            if (RogueRadio.IsChecked == true) return "Вор";
            return "Не выбран";
        }
        private List<string> GetSelectedSkills()
        {
            List<string> skills = new List<string>();
            if (SmithingCheck.IsChecked == true)
                skills.Add("Кузнечное дело");
            if (AlchemyCheck.IsChecked == true)
                skills.Add("Алхимия");
            if (PotionCheck.IsChecked == true)
                skills.Add("Зельеварение");
            if (LockpickCheck.IsChecked == true)
                skills.Add("Взлом замков");
            if (StealthCheck.IsChecked == true)
                skills.Add("Скрытность");
            return skills;
        }

        private void InitializeSkillCosts()
        {
            skillCosts[SmithingCheck] = 3;
            skillCosts[AlchemyCheck] = 4;
            skillCosts[PotionCheck] = 4;
            skillCosts[LockpickCheck] = 2;
            skillCosts[StealthCheck] = 3;
        }

        // Ограничения для Воина
        private void WarriorRadio_Checked(object sender, RoutedEventArgs e)
        {
            SmithingCheck.IsEnabled = true;
            AlchemyCheck.IsEnabled = false;
            PotionCheck.IsEnabled = false;
            LockpickCheck.IsEnabled = false;
            StealthCheck.IsEnabled = true;

            AlchemyCheck.IsChecked = false;
            PotionCheck.IsChecked = false;
            LockpickCheck.IsChecked = false;
        }

        // Ограничения для Мага
        private void MageRadio_Checked(object sender, RoutedEventArgs e)
        {
            SmithingCheck.IsEnabled = false;
            LockpickCheck.IsEnabled = false;
            StealthCheck.IsEnabled = false;

            AlchemyCheck.IsEnabled = true;
            PotionCheck.IsEnabled = true;

            SmithingCheck.IsChecked = false;
            LockpickCheck.IsChecked = false;
            StealthCheck.IsChecked = false;
        }

        // Ограничения для Лучника
        private void ArcherRadio_Checked(object sender, RoutedEventArgs e)
        {
            SmithingCheck.IsEnabled = true;
            StealthCheck.IsEnabled = true;

            AlchemyCheck.IsEnabled = false;
            PotionCheck.IsEnabled = false;
            LockpickCheck.IsEnabled = false;

            AlchemyCheck.IsChecked = false;
            PotionCheck.IsChecked = false;
            LockpickCheck.IsChecked = false;
        }

        // Ограничения для Вора
        private void RogueRadio_Checked(object sender, RoutedEventArgs e)
        {
            LockpickCheck.IsEnabled = true;
            StealthCheck.IsEnabled = true;
            AlchemyCheck.IsEnabled = true;

            SmithingCheck.IsEnabled = false;
            PotionCheck.IsEnabled = false;

            SmithingCheck.IsChecked = false;
            PotionCheck.IsChecked = false;
        }

        private void UpdateSkillPoints()
        {
            SkillPointsText.Text = $"Очки навыков: {remainingSkillPoints} / {maxSkillPoints}";
        }

        private void SkillCheck_Changed(object sender, RoutedEventArgs e)
        {
            CheckBox changed = (CheckBox)sender;
            int cost = skillCosts[changed];

            if (changed.IsChecked == true)
            {
                if (remainingSkillPoints >= cost)
                {
                    remainingSkillPoints -= cost;
                }
                else
                {
                    changed.IsChecked = false;
                    MessageBox.Show(
                        $"Недостаточно очков навыков! (осталось {remainingSkillPoints})",
                        "Лимит навыков",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }
            }
            else
            {
                remainingSkillPoints += cost; // возвращаем очки
            }

            UpdateSkillPoints();
        }
    }
}