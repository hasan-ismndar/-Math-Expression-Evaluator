# Math Expression Evaluator

C# Console Application that parses and evaluates mathematical expressions using the **Shunting-Yard Algorithm**.

##  Overview

The program processes mathematical strings by:
1.  **Tokenizing**: Identifying numbers, operators, and brackets.
2.  **Converting**: Transforming Infix notation to **Reverse Polish Notation (RPN)**.
3.  **Evaluating**: Computing the final result using a Stack-based approach.



## 💻 Example

For the input expression:  
`4 + 18 / (9 - 3)`

1.  **Infix**: `4 + 18 / (9 - 3)`
2.  **Post-fix (RPN)**: `4 18 9 3 - / +`
3.  **Result**: `7`

## 🛠️ Requirements

* **.NET 8.0 SDK** or higher.

## 🏃 How to Run

1.  **Clone the repository**:
    ```bash
    git clone [https://github.com/yourusername/your-repo-name.git](https://github.com/yourusername/your-repo-name.git)
    ```
2.  **Navigate to the folder**:
    ```bash
    cd MathExpressionEvaluator
    ```
3.  **Execute the app**:
    ```bash
    dotnet run
    ```

## 📝 License
This project is open-source and available under the MIT License.