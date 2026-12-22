import { Award } from "lucide-react";

// Add your other three certifications to this list
const certifications = [
  { name: "Enterprise Design Thinking Practitioner", issuer: "IBM" },
  { name: "Sprint Challenge (training and certification)", issuer: "Umuzi" },
  { name: "N6 Electrical Engineering", issuer: "Vhembe TVET College" },
];

export const CertificationSection = () => (
  <section id="certifications" className="py-24 px-4 relative">
    <div className="container mx-auto max-w-5xl">
      <h2 className="text-3xl md:text-4xl font-bold mb-4 text-center">
        Certifications
      </h2>
      <p className="text-center text-muted-foreground mb-12">
        Formal training that supports my work in data, software and engineering.
      </p>

      <ul className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-6 text-left">
        {certifications.map(({ name, issuer }) => (
          <li key={name} className="gradient-border bg-card p-6">
            <Award className="h-6 w-6 text-primary mb-4" />
            <h3 className="text-xl font-semibold">{name}</h3>
            <p className="text-sm text-muted-foreground mt-2">{issuer}</p>
          </li>
        ))}
      </ul>
    </div>
  </section>
);