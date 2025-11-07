using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net;
using System.Numerics;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia;
using Avalonia.Controls.Converters;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;


namespace Calculator.ViewModels;


public partial class MainWindowViewModel : ObservableObject
{
    public static readonly string separator = "----------------------";
    public List<string> Equation = new();

    [ObservableProperty]
    private string displayText = "0";
    [ObservableProperty]
    private string equationText = "";
    public IRelayCommand ClearCommand { get; set; }
    public IRelayCommand ClearEquationCommand { get; set; }
    public IRelayCommand BackspaceCommand { get; set; }
    public IRelayCommand SolveCommand { get; set; }
    public IRelayCommand<string> AddCharCommand { get; set; }
    public IRelayCommand<string> AddOperationCommand { get; set; }

    public MainWindowViewModel()
    {
        Console.WriteLine(separator);//prints out a line of separator
        
        //Assigning commands to new relay commands
        ClearCommand = new RelayCommand(Clear);
        ClearEquationCommand = new RelayCommand(ClearEquation);
        BackspaceCommand = new RelayCommand(Backspace);
        SolveCommand = new RelayCommand(Solve);
        AddCharCommand = new RelayCommand<string>(AddChar);
        AddOperationCommand = new RelayCommand<string>(operation);
    }



    private void Clear() => DisplayText = "0";

    private void ClearEquation() { Equation = new List<string>(); EquationText = ""; }

    private void UpdateEqText() => EquationText = string.Join(" ", Equation);
    private void AddChar(string c)
    {
        if (DisplayText == "0")
            DisplayText = c;
        else
            DisplayText += c;
    }
    private void operation(string Operator)
    {
        Equation.Add(DisplayText);
        Equation.Add(Operator);
        UpdateEqText();
        Clear();
    }

    private async void Solve()
    {
        Equation.Add(DisplayText);

        Console.WriteLine(string.Join(" ", Equation));

        Clear();
        int step = 1;//the step var is for the math operation priority like step 1 is * and / step 2 is + and -
        while (step <= 2)
        {
            int index = -1;
            for (int i = 0; i < Equation.Count; i++)
            {
                if (step == 1)
                {
                    if (Equation[i] == "*" || Equation[i] == "/")
                    {
                        index = i;
                        break;
                    }
                }

                else if (Equation[i] == "+" || Equation[i] == "-")
                {
                    index = i;
                    break;
                }
            }
            if (index == -1)
            { step++; continue; }




            decimal firstNum = Convert.ToDecimal(Equation[index - 1]);
            decimal secondNum = Convert.ToDecimal(Equation[index + 1]);
            string mathOperator = Equation[index];
            
            if(mathOperator == "/" && secondNum == 0) { //checks for zero division
                Console.Beep();//will do a beep sound on zero division
                Clear();ClearEquation(); //clears the Equation and the display
                Console.WriteLine("[Error] ZeroDivisionError : Division by zero is undefined");
                Console.WriteLine(separator);
                return; //aborts adding this operation on zero division
            }
            decimal result = 0;



            result = mathOperator switch 
            {
                "*" => firstNum * secondNum,
                "/" => firstNum / secondNum,
                "+" => firstNum + secondNum,
                "-" => firstNum - secondNum,
                _ => throw new InvalidOperationException($"Invalid operator: {mathOperator}")
            };



            Equation[index - 1] = result.ToString();
            Equation.RemoveAt(index);
            Equation.RemoveAt(index);

            Console.WriteLine(string.Join(" ", Equation));

        }
        DisplayText = Equation[0];
        ClearEquation();
        Console.WriteLine("----------------------");
    }

    private void Backspace()
    {
        if (!string.IsNullOrEmpty(DisplayText) || DisplayText != "0")
            DisplayText = DisplayText[..^1]; // removes last character
    }
}
