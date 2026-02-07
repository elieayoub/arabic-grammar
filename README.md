# مُدَقِّق القَواعِد العَرَبِيَّة | Arabic Grammar Checker

A full-stack web application for checking Arabic grammar and explaining the rules applied, including support for Arabic vowel marks (harakat/حَرَكَات).

## Project Structure

```
App/
├── ArabicGrammarApi/          # .NET 10 Web API Backend
│   ├── Controllers/           # API endpoints
│   ├── Models/                # Data models
│   ├── Services/              # Business logic
│   └── Program.cs             # Application entry point
│
└── arabic-grammar-ui/         # Angular 19 Frontend
    └── src/
        └── app/
            ├── components/    # UI components
            ├── models/        # TypeScript interfaces
            └── services/      # API services
```

## Features

### Grammar Checking
- **Harakat (الحركات)**: Validates vowel mark placement and usage
- **Sun & Moon Letters (الحروف الشمسية والقمرية)**: Checks proper assimilation rules with "ال"
- **Tanwin (التنوين)**: Validates nunation marks position and usage
- **Taa Marbuta (التاء المربوطة)**: Ensures proper placement at word endings
- **Hamza (الهمزة)**: Validates hamza placement rules
- **Shadda (الشدة)**: Checks consonant doubling rules

### Harakat Reference
The application includes a comprehensive reference for all Arabic vowel marks:

| Haraka | Name | Arabic Name | Sound |
|--------|------|-------------|-------|
| َ | Fatha | فَتْحَة | a |
| ُ | Damma | ضَمَّة | u |
| ِ | Kasra | كَسْرَة | i |
| ْ | Sukun | سُكُون | (none) |
| ّ | Shadda | شَدَّة | doubled |
| ً | Fathatan | فَتْحَتَان | an |
| ٌ | Dammatan | ضَمَّتَان | un |
| ٍ | Kasratan | كَسْرَتَان | in |

## Prerequisites

- **.NET 10 SDK** - [Download](https://dotnet.microsoft.com/download)
- **Node.js 18+** - [Download](https://nodejs.org/)
- **Angular CLI** - Install with `npm install -g @angular/cli`

## Running the Application

### Backend (.NET API)

```bash
cd ArabicGrammarApi
dotnet run --launch-profile http
```

The API will be available at: `http://localhost:5236`

### Frontend (Angular)

```bash
cd arabic-grammar-ui
npm install
ng serve
```

The UI will be available at: `http://localhost:4200`

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/grammar/check` | Check grammar of Arabic text |
| GET | `/api/grammar/harakat` | Get list of all harakat with descriptions |
| GET | `/api/grammar/rules` | Get all grammar rules reference |

### Example Request

```json
POST /api/grammar/check
Content-Type: application/json

{
  "text": "الشَّمْسُ مُشْرِقَةٌ"
}
```

### Example Response

```json
{
  "originalText": "الشَّمْسُ مُشْرِقَةٌ",
  "correctedText": "الشَّمْسُ مُشْرِقَةٌ",
  "isCorrect": true,
  "issues": [],
  "appliedRules": [
    {
      "ruleName": "Sun Letters Rule (Al-Shamsiyya)",
      "ruleNameArabic": "قاعدة الحروف الشمسية",
      "description": "When 'ال' precedes a sun letter, the 'ل' is silent and the following letter is doubled",
      "descriptionArabic": "عندما تسبق 'ال' حرفاً شمسياً، تُدغم اللام في الحرف الذي يليها ويُشدَّد",
      "category": "Al-Shamsiyya/Qamariyya",
      "passed": true,
      "details": "'ش' is a sun letter (حرف شمسي). The 'ل' should assimilate."
    }
  ]
}
```

## Technology Stack

- **Backend**: .NET 10, ASP.NET Core Web API
- **Frontend**: Angular 19, TypeScript, SCSS
- **Fonts**: Amiri (Arabic), Inter (Latin)

## About Harakat (الحركات)

In Arabic, vowels are not separate letters but diacritical marks (harakat) placed on consonants. Unlike French or English where vowels are distinct letters, Arabic uses these marks to indicate pronunciation:

- **الفَتْحَة (Fatha)**: A small diagonal line above the letter, producing an "a" sound
- **الضَمَّة (Damma)**: A small و-shaped mark above the letter, producing a "u" sound  
- **الكَسْرَة (Kasra)**: A small diagonal line below the letter, producing an "i" sound
- **السُكُون (Sukun)**: A small circle above the letter, indicating no vowel
- **الشَدَّة (Shadda)**: A w-shaped mark indicating the consonant is doubled
- **التنوين (Tanwin)**: Double harakat at word endings indicating indefiniteness

## License

MIT License
