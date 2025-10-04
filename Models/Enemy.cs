using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Mdk0201_SRS1_Var2.Models
{
    /// <summary>
    /// Класс противника для хранения информации о враге
    /// </summary>
    public class Enemy : INotifyPropertyChanged
    {
        [JsonInclude]
        private string _name;
        [JsonInclude]
        private int _health;
        [JsonInclude]
        private int _damage;
        [JsonInclude]
        private double _speed;
        [JsonInclude]
        private int _reward;
        [JsonInclude]
        private string _iconPath;

        // Публичные свойства для привязки данных
        public string Name
        {
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged(nameof(Name));
            }
        }

        public int Health
        {
            get => _health;
            set
            {
                _health = value;
                OnPropertyChanged(nameof(Health));
            }
        }

        public int Damage
        {
            get => _damage;
            set
            {
                _damage = value;
                OnPropertyChanged(nameof(Damage));
            }
        }

        public double Speed
        {
            get => _speed;
            set
            {
                _speed = value;
                OnPropertyChanged(nameof(Speed));
            }
        }

        public int Reward
        {
            get => _reward;
            set
            {
                _reward = value;
                OnPropertyChanged(nameof(Reward));
            }
        }

        public string IconPath
        {
            get => _iconPath;
            set
            {
                _iconPath = value;
                OnPropertyChanged(nameof(IconPath));
            }
        }

        // Конструкторы
        public Enemy() { }

        public Enemy(string name, int health, int damage, double speed, int reward, string iconPath)
        {
            _name = name;
            _health = health;
            _damage = damage;
            _speed = speed;
            _reward = reward;
            _iconPath = iconPath;
        }

        // Методы для получения данных (геттеры)
        public string GetName() => _name;
        public int GetHealth() => _health;
        public int GetDamage() => _damage;
        public double GetSpeed() => _speed;
        public int GetReward() => _reward;
        public string GetIconPath() => _iconPath;

        /// <summary>
        /// Метод для обновления данных противника
        /// </summary>
        public void Update(string name, int health, int damage, double speed, int reward, string iconPath)
        {
            Name = name;
            Health = health;
            Damage = damage;
            Speed = speed;
            Reward = reward;
            IconPath = iconPath;
        }

        // Реализация INotifyPropertyChanged
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
