using System;
using System.Collections.Generic;

namespace MentalCare
{
    // Класс для хранения данных о дыхательных сессиях
    public class BreathingSession
    {
        public int Id { get; set; }
        public DateTime SessionDate { get; set; }
        public string Technique { get; set; }
        public int DurationSeconds { get; set; }
        public bool IsCompleted { get; set; }
    }

    // Класс для хранения данных о настроении
    public class MoodRecord
    {
        public int Id { get; set; }
        public DateTime RecordDate { get; set; }
        public string MoodLevel { get; set; } // "Sad", "Neutral", "Happy", "Great"
        public string Notes { get; set; }
    }

    // Класс для хранения напоминаний
    public class Reminder
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime ReminderTime { get; set; }
        public bool IsActive { get; set; }
    }

    // Класс для хранения техник экстренной помощи
    public class EmergencyTechnique
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Steps { get; set; }
    }
}