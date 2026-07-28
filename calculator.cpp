// calculator.cpp
// A menu-driven Scientific Calculator (console UI) in C++
// Compile:  g++ -std=c++17 -O2 -o calculator calculator.cpp
// Run:      ./calculator

#include <iostream>
#include <cmath>
#include <limits>
#include <iomanip>
#include <string>

using namespace std;

const double PI = 3.14159265358979323846;

void clearInput() {
    cin.clear();
    cin.ignore(numeric_limits<streamsize>::max(), '\n');
}

double readNumber(const string& prompt) {
    double value;
    cout << prompt;
    while (!(cin >> value)) {
        cout << "  Invalid input, please enter a number: ";
        clearInput();
    }
    return value;
}

unsigned long long factorial(int n) {
    if (n < 0) return 0;
    unsigned long long result = 1;
    for (int i = 2; i <= n; ++i) result *= i;
    return result;
}

void printHeader() {
    cout << "\n==============================================\n";
    cout << "           SCIENTIFIC CALCULATOR (C++)\n";
    cout << "==============================================\n";
    cout << " 1  Add            (a + b)\n";
    cout << " 2  Subtract       (a - b)\n";
    cout << " 3  Multiply       (a * b)\n";
    cout << " 4  Divide         (a / b)\n";
    cout << " 5  Power           (a ^ b)\n";
    cout << " 6  Square Root     sqrt(a)\n";
    cout << " 7  Sine            sin(a) [degrees]\n";
    cout << " 8  Cosine          cos(a) [degrees]\n";
    cout << " 9  Tangent         tan(a) [degrees]\n";
    cout << "10  Natural Log     ln(a)\n";
    cout << "11  Log base 10     log10(a)\n";
    cout << "12  Factorial       n!\n";
    cout << "13  Exponential     e^a\n";
    cout << "14  Percentage      a% of b\n";
    cout << " 0  Exit\n";
    cout << "==============================================\n";
}

int main() {
    cout << fixed << setprecision(6);
    int choice;

    while (true) {
        printHeader();
        cout << "Select an option: ";
        if (!(cin >> choice)) {
            clearInput();
            cout << "Please enter a valid menu number.\n";
            continue;
        }

        if (choice == 0) {
            cout << "Goodbye!\n";
            break;
        }

        double a, b, result;

        switch (choice) {
            case 1:
                a = readNumber("Enter a: ");
                b = readNumber("Enter b: ");
                result = a + b;
                cout << "Result: " << a << " + " << b << " = " << result << "\n";
                break;
            case 2:
                a = readNumber("Enter a: ");
                b = readNumber("Enter b: ");
                result = a - b;
                cout << "Result: " << a << " - " << b << " = " << result << "\n";
                break;
            case 3:
                a = readNumber("Enter a: ");
                b = readNumber("Enter b: ");
                result = a * b;
                cout << "Result: " << a << " * " << b << " = " << result << "\n";
                break;
            case 4:
                a = readNumber("Enter a: ");
                b = readNumber("Enter b: ");
                if (b == 0) {
                    cout << "Error: division by zero.\n";
                } else {
                    result = a / b;
                    cout << "Result: " << a << " / " << b << " = " << result << "\n";
                }
                break;
            case 5:
                a = readNumber("Enter base a: ");
                b = readNumber("Enter exponent b: ");
                result = pow(a, b);
                cout << "Result: " << a << " ^ " << b << " = " << result << "\n";
                break;
            case 6:
                a = readNumber("Enter a: ");
                if (a < 0) {
                    cout << "Error: cannot take sqrt of a negative number.\n";
                } else {
                    cout << "Result: sqrt(" << a << ") = " << sqrt(a) << "\n";
                }
                break;
            case 7:
                a = readNumber("Enter angle in degrees: ");
                cout << "Result: sin(" << a << ") = " << sin(a * PI / 180.0) << "\n";
                break;
            case 8:
                a = readNumber("Enter angle in degrees: ");
                cout << "Result: cos(" << a << ") = " << cos(a * PI / 180.0) << "\n";
                break;
            case 9:
                a = readNumber("Enter angle in degrees: ");
                cout << "Result: tan(" << a << ") = " << tan(a * PI / 180.0) << "\n";
                break;
            case 10:
                a = readNumber("Enter a: ");
                if (a <= 0) {
                    cout << "Error: ln undefined for a <= 0.\n";
                } else {
                    cout << "Result: ln(" << a << ") = " << log(a) << "\n";
                }
                break;
            case 11:
                a = readNumber("Enter a: ");
                if (a <= 0) {
                    cout << "Error: log10 undefined for a <= 0.\n";
                } else {
                    cout << "Result: log10(" << a << ") = " << log10(a) << "\n";
                }
                break;
            case 12: {
                int n = (int)readNumber("Enter a non-negative integer n: ");
                if (n < 0) {
                    cout << "Error: factorial undefined for negative numbers.\n";
                } else {
                    cout << "Result: " << n << "! = " << factorial(n) << "\n";
                }
                break;
            }
            case 13:
                a = readNumber("Enter exponent a: ");
                cout << "Result: e^" << a << " = " << exp(a) << "\n";
                break;
            case 14:
                a = readNumber("Enter percentage a (e.g. 20 for 20%): ");
                b = readNumber("Enter value b: ");
                result = (a / 100.0) * b;
                cout << "Result: " << a << "% of " << b << " = " << result << "\n";
                break;
            default:
                cout << "Invalid option, please choose a number from the menu.\n";
        }
    }

    return 0;
}
