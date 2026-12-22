import { Link } from "react-router-dom";
import { BarChart3, Code, Database, GitBranch, GraduationCap } from "lucide-react";
import { siteConfig } from "@/data/siteConfig";
import resume from "@/assets/document/my_resume.pdf";

const details = [
  ["Full name", siteConfig.fullName],
  ["Career focus", "Data Analytics"],
  ["Qualification", "Electrical Engineering"],
  ["Core skills", "SQL, Python, Excel, Pandas, C#, .NET, React"],
];

const areas = [
  [BarChart3, "Data Analytics", "Cleaning and exploring data with SQL, Python, Pandas and Excel to identify trends and support decisions."],
  [Database, "Data Management", "Writing queries and working with relational and NoSQL databases."],
  [Code, "Software Development", "Building full-stack applications with C#, .NET, React and Node.js."],
  [GitBranch, "Collaboration", "Managing projects and working with teams using Git and GitHub."],
  [GraduationCap, "Engineering Foundation", "Applying analytical thinking and troubleshooting from my electrical engineering studies."],
];

export const AboutSection = () => (
  <section id="about" className="py-24 px-4 relative">
    <div className="container mx-auto max-w-5xl">
      <h2 className="text-3xl md:text-4xl font-bold mb-12 text-center">
        About <span className="text-primary">Me</span>
      </h2>

      <div className="grid grid-cols-1 md:grid-cols-2 gap-12 items-start text-left">
        <div className="space-y-6">
          <h3 className="text-2xl font-semibold">
            Junior Data Analyst with a software development background
          </h3>
          <p className="text-muted-foreground">
            I turn raw data into clear information that helps people make
            better decisions. I work with SQL, Python, Pandas and Excel, and
            I am growing my skills in data visualisation and reporting.
          </p>
          <p className="text-muted-foreground">
            My experience in software development means I understand how data
            is created and stored, not only how to analyse it. My electrical
            engineering studies gave me a structured approach to problem
            solving.
          </p>

          <dl className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            {details.map(([term, value]) => (
              <div key={term}>
                <dt className="text-sm text-primary">{term}</dt>
                <dd className="text-sm text-muted-foreground">{value}</dd>
              </div>
            ))}
          </dl>

          <div className="flex flex-col sm:flex-row gap-4 pt-4">
            <Link to="/contact" className="cosmic-button text-center">
              Get in touch
            </Link>
            <a
              href={resume}
              download
              className="px-6 py-2 border border-primary text-primary hover:bg-primary/10 text-center"
            >
              Download CV
            </a>
          </div>
        </div>

        <div className="space-y-4">
          {areas.map(([Icon, title, text]) => (
            <div key={title} className="gradient-border bg-card p-5 flex gap-4">
              <Icon className="h-6 w-6 text-primary shrink-0" />
              <div>
                <h4 className="font-semibold text-lg">{title}</h4>
                <p className="text-muted-foreground">{text}</p>
              </div>
            </div>
          ))}
        </div>
      </div>
    </div>
  </section>
);