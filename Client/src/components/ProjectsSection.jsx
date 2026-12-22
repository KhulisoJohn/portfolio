import { ArrowRight, ExternalLink, Github } from "lucide-react";
import { projects } from "@/data/projects";

const isLink = (url) => Boolean(url) && url !== "#";

const linkClass =
  "flex items-center gap-2 px-3 py-2 text-sm border border-primary text-primary hover:bg-primary hover:text-primary-foreground transition-colors";

export const ProjectsSection = () => (
  <section id="projects" className="py-24 px-4 relative">
    <div className="container mx-auto max-w-6xl">
      <h2 className="text-3xl md:text-4xl font-bold mb-4 text-center">
        Featured <span className="text-primary">Projects</span>
      </h2>
      <p className="text-center text-muted-foreground mb-12 max-w-2xl mx-auto">
        A selection of my data analytics and software development work.
      </p>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6 text-left">
        {projects.map((project) => (
          <article
            key={project.id}
            className="group gradient-border bg-card overflow-hidden flex flex-col"
          >
            <div className="w-full aspect-video overflow-hidden border-b border-border">
              {isLink(project.image) ? (
                <img
                  src={project.image}
                  alt={`${project.title} cover`}
                  loading="lazy"
                  className="w-full h-full object-cover object-top transition-transform duration-500 group-hover:scale-105"
                />
              ) : (
                <div aria-hidden="true" className="w-full h-full flex items-center justify-center text-center px-4 text-primary">
                  &gt; {project.title}_
                </div>
              )}
            </div>

            <div className="p-5 flex flex-col flex-1">
              <h3 className="text-2xl font-semibold mb-2">{project.title}</h3>
              <p className="text-muted-foreground text-sm mb-4">
                {project.description}
              </p>

              <ul className="flex flex-wrap gap-2 mb-5">
                {project.tags.map((tag) => (
                  <li key={tag} className="px-2 py-1 text-xs border border-border">
                    {tag}
                  </li>
                ))}
              </ul>

              <div className="flex flex-wrap gap-3 mt-auto">
                {isLink(project.demoUrl) && (
                  <a href={project.demoUrl} target="_blank" rel="noopener noreferrer" className={linkClass}>
                    <ExternalLink size={16} /> Live site
                  </a>
                )}
                {isLink(project.githubUrl) && (
                  <a href={project.githubUrl} target="_blank" rel="noopener noreferrer" className={linkClass}>
                    <Github size={16} /> GitHub
                  </a>
                )}
              </div>
            </div>
          </article>
        ))}
      </div>

      <div className="text-center mt-12">
        <a
          className="cosmic-button w-fit flex items-center mx-auto gap-2"
          href="https://github.com/KhulisoJohn"
          target="_blank"
          rel="noopener noreferrer"
        >
          Check my GitHub <ArrowRight size={16} />
        </a>
      </div>
    </div>
  </section>
);