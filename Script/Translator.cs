using System.Collections.Generic;
public static class Translator {
  // Словарь: [Код языка] -> [Ключ фразы] -> [Перевод]
    public static readonly Dictionary<string, Dictionary<string, string>> Phrases = new Dictionary<string, Dictionary<string, string>>
    {
        { "ru", new Dictionary<string, string> {
            { "start", "Игра начинается. Кто-то из вас — убийца." },
            { "morning", "Утро! Граждане обсуждают подозреваемых." },
            { "night", "Наступает ночь. Город засыпает..." },
            { "no_votes", "Сегодня никто не проголосовал." },
            { "police_found", "Полиция нашла след! {0} кажется подозрительным." },
            { "police_honest", "Полиция проверила {0}. Он кажется честным." },
            { "voted_out", "Игрок {0} был {1}." },
            { "welcome", "Игрок {0} присоединился к игре!" },
            { "left", "Игрок {0} покинул город." },
            { "mafia_win", "МАФИЯ ПОБЕДИЛА!" },
           { "citizens_win", "МИРНЫЕ ЖИТЕЛИ ПОБЕДИЛИ!" },
           { "vote_cast", "Голос принят за игрока номер {0}." },
           { "doctor_saved", "Мафия напала, но Доктор спас жертву!" },
           { "mafia_kill", "Игрок {0} был убит мафией." },
           { "role_mafia", "Мафией" },
{ "role_doctor", "Доктором" },
{ "role_police", "Полицейским" },
{ "role_civilian", "Мирным жителем" },
{ "preparing", "Приготовьтесь! День начнется через {0} секунд." },
        }},
        { "lv", new Dictionary<string, string> {
            { "start", "Spēle sākas. Kāds no jums ir slepkava." },
            { "morning", "Labrīt! Pilsētnieki apspriežas." },
            { "night", "Iestājas nakts. Pilsēta aizmigusi..." },
            { "no_votes", "Šodien balsojumu nav." },
            { "police_found", "Policija atrada pēdas! {0} izskatās aizdomīgs." },
            { "police_honest", "Policija pārbaudīja {0}. Viņš šķiet godīgs." },
            { "voted_out", "Spēlētājs {0} bija {1}." },
            { "welcome", "Spēlētājs {0} pievienojās spēlei!" },
            { "left", "Spēlētājs {0} pameta pilsētu." },
            { "mafia_win", "MAFIJA IR UZVARĒJUSI!" },
           { "citizens_win", "PILSĒTNIEKI IR UZVARĒJUŠI!" },
           { "vote_cast", "Balss nodota par spēlētāju numur {0}." },
           { "doctor_saved", "Mafija uzbruka, bet Ārsts izglāba upuri!" },
           { "mafia_kill", "Spēlētāju {0} nogalināja mafija." },
           { "role_mafia", "Mafija" },
           { "preparing", "Sagatavojieties! Diena sāksies pēc {0} sekundēm." },
{ "role_doctor", "Ārsts" },
{ "role_police", "Policists" },
{ "role_civilian", "Pilsētnieks" },
        }},
        { "en", new Dictionary<string, string> {
            { "start", "The game begins. Someone among you is a killer." },
            { "morning", "Morning! Citizens are discussing." },
            { "night", "Night falls. Silence..." },
            { "no_votes", "No votes today." },
            { "police_found", "The Police found a trace! {0} is suspicious." },
            { "police_honest", "The Police checked {0}. They seem honest." },
            { "voted_out", "Player {0} was {1}." },
            { "welcome", "A player {0} has joined the game!" },
            { "left", "The player {0} left the game." },
            { "mafia_win", "MAFIA WON!" },
           { "citizens_win", "CITIZENS WON!" },
           { "vote_cast", "Vote cast for Player number {0}." },
           { "doctor_saved", "The Mafia attacked, but the Doctor saved the victim!" },
           { "mafia_kill", "Player {0} was killed by the mafia." },
           { "role_mafia", "Mafia" },
{ "role_doctor", "Doctor" },
{ "role_police", "Police" },
{ "role_civilian", "Civilian" },
{ "preparing", "Get ready! The day starts in {0} seconds." },

        }}
    };

   public static string GetText(string key, string lang, params object[] args)
{
    // 1. Проверяем наличие языка
    if (!Phrases.ContainsKey(lang)) lang = "en";

    // 2. Проверяем наличие ключа в выбранном языке, иначе ищем в английском
    string format;
    if (Phrases[lang].ContainsKey(key))
    {
        format = Phrases[lang][key];
    }
    else if (Phrases["en"].ContainsKey(key))
    {
        format = Phrases["en"][key];
    }
    else
    {
        // ЕСЛИ КЛЮЧ НЕ НАЙДЕН ВООБЩЕ:
        
        return key; // Возвращаем сам ключ "role_mafia", чтобы не было ошибки
    }

    try {
        return string.Format(format, args);
    } catch {
        return format;
    }
}
}
