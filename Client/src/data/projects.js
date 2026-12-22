//import carePushImg from "../assets/images/carepush.png";
import learnerSupportImg from "../assets/images/learnersupport.png";
import pharmacySalesImg from "../assets/images/drugsales.png";
import vadEnterpriseImg from "../assets/images/VADENterprise.png";
import curriculumImg from "../assets/images/Curriculum.png";

export const projects = [
  {
    id: 1,
    category: "data analyst",
    title: "Jobs Scraper and Analysis",
    description:
      "A beginner-friendly scraper that collects listings from the Fake Python Jobs practice site, saves them to CSV and analyses them with pandas.",
    image: null,
    tags: ["Python", "Pandas", "Jupyter"],
    demoUrl: null,
    githubUrl: "https://github.com/KhulisoJohn/jobs-scraper-and-analysis",
  },
  {
    id: 2,
    category: "data analyst",
    title: "Pharmaceutical Sales Analysis",
    description:
      "Daily pharmacy sales (2014-2019) across 8 ATC drug categories, answering a pharmacy manager's stock-planning questions.",
    image: pharmacySalesImg,
    tags: ["Python", "Pandas", "Matplotlib"],
    demoUrl: null,
    githubUrl: "https://github.com/KhulisoJohn/Analysing-pharmaceutical-sales-data",
  },
  {
    id: 3,
    category: "data analyst",
    title: "Learner Support Prioritisation",
    description:
      "A transparent, rule-based way to decide which learners may benefit from a supportive check-in first, built in Excel on public data.",
    image: learnerSupportImg,
    tags: ["Excel", "EDA", "Fairness"],
    demoUrl: null,
    githubUrl: "https://github.com/KhulisoJohn/Learner_Support_Prioritisation_Analysis",
  },
  {
    id: 4,
    category: "data analyst",
    title: "Beyond the Matric Pass",
    description:
      "Research into whether South Africa's post-school education system is expanding fast enough for growing learner numbers.",
    image: null,
    tags: ["Data Analytics", "Research"],
    demoUrl: null,
    githubUrl: "https://github.com/KhulisoJohn/Beyond-the-Matric-Pass",
  },
  {
    id: 5,
    category: "software development",
    title: "CarePush",
    description:
      "A QR-linked digital patient record system to replace slow paper file retrieval in public healthcare, built by DTS Team 2.",
    image: null,
    tags: ["C#", "ASP.NET Core", "PostgreSQL"],
    demoUrl: null,
    githubUrl: "https://github.com/KhulisoJohn/CarePush",
  },
  {
    id: 6,
    category: "software development",
    title: "Donwa Community Initiative",
    description:
      "A mini app that calculates a class average, assigns letter grades and shows whether a student passed or failed.",
    image: null,
    tags: ["TypeScript"],
    demoUrl: null,
    githubUrl: "https://github.com/KhulisoJohn/Donwa-Community-initiative",
  },
];

// Client work: shown on the Services page (MyWork).
// Repositories are private, so no githubUrl.
export const clientProjects = [
  {
    id: 1,
    category: "software development",
    title: "VAD Enterprise Website",
    description:
      "A website for VAD Enterprise's academic services, built for a real client.",
    image: vadEnterpriseImg,
    tags: ["React", "TypeScript"],
    demoUrl: "https://YOUR-LIVE-URL",
    highlights: [
      "Built for a real client from their requirements",
      "TODO: add one concrete feature",
    ],
  },
  {
    id: 3,
    category: "software development",
    title: "VAD Enterprise Curriculum Review System",
    description:
      "An AI-assisted system that reviews higher-education programmes against the skills industry needs.",
    image: curriculumImg,
    tags: [".NET 9", "Clean Architecture", "AI"],
    demoUrl: null,
    highlights: [
      "Reviews programmes against industry skill requirements",
      "Built on .NET 9 with Clean Architecture",
      "TODO: add a result or feature, e.g. what the report shows",
    ],
  },
];