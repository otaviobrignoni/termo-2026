# Termo 2026

## Demonstração

![Demo GIF](https://i.imgur.com/pBLxfVr.gif)

## Visão Geral
Um jogo de adivinhação de palavras implementado em C# com .NET 10. Inspirado no Wordle, o Termo desafia você a adivinhar uma palavra de 5 letras em até 5 tentativas.

## 🎯 Funcionalidades

- Interface gráfica em console
- Feedback visual com cores para cada tentativa
- Lista de palavras carregada dinamicamente do arquivo `words.txt`
- Seleção aleatória da palavra-alvo

## 🎮 Como Jogar

1. O jogo selecionará aleatoriamente uma palavra de 5 letras
2. Você tem **5 tentativas** para adivinhar a palavra
3. Digite as letras uma por uma durante cada tentativa
4. As letras serão coloridas para indicar o resultado:
   - 🟩 **Verde**: A letra está na posição correta
   - 🟨 **Amarelo**: A letra existe na palavra, mas está na posição errada
   - 🔴 **Vermelho**: A letra não existe na palavra

## 📝 Controles

- **Letras (A-Z)**: Digite as letras da sua tentativa
- **Backspace**: Remova a última letra digitada
- **Enter**: Avance para a próxima tentativa
- **Enter (final)**: Saia do jogo

## ⚙️ Especificações do Jogo

- **Comprimento da palavra**: 5 letras
- **Máximo de tentativas**: 5
- **Palavras válidas**: Carregadas de `words.txt`

## 📦 Compilação e Execução

### Via linha de comando:

```bash
dotnet build
```
```
dotnet run --project Termo.ConsoleApp
````
## 🛠️ Requisitos

- .NET 10.0 ou superior
