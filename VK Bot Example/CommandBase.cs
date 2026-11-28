using System;
using System.Collections.Generic;
using System.Text;

namespace VK_Bot_Example
{
    public abstract class CommandBase : ICommand
    {
        public abstract string Name { get; }
        public abstract string Description { get; }
        public abstract string Execute(string[] args);

        protected string FormatError(string message) => $"Ошибка: {message}";
    }
}
