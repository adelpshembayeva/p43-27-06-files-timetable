static class LessonParser
{
    // Условие: README.md, пункт 1.
    public static Lesson? ParseLine(string line)
    {
        if (string.IsNullOrWhiteSpace(line))
            return null;

        string[] parts = line.Split(';');

        if (parts.Length != 4)
            return null;

        if (!int.TryParse(parts[0].Trim(), out int day))
            return null;

        if (!int.TryParse(parts[1].Trim(), out int pair))
            return null;

        if (day < 1 || day > 6)
            return null;

        if (pair < 1 || pair > 6)
            return null;

        string subject = parts[2].Trim();
        string room = parts[3].Trim();

        if (subject == "")
            return null;

        return new Lesson(day, pair, subject, room);
    }
}