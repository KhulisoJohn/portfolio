
const API_BASE_URL = (
  import.meta.env.VITE_API_URL ||
  "https://portfolio-1rww.onrender.com/api"
).replace(/\/+$/, "");

async function handleResponse(res) {
  if (!res.ok) {
    let message = `Request failed with status ${res.status}`;

    try {
      const data = await res.json();

      message =
        data.message ||
        data.title ||
        data.error ||
        message;

      if (data.errors) {
        const validationMessages = Object.values(data.errors)
          .flat()
          .join(" ");

        if (validationMessages) {
          message = validationMessages;
        }
      }
    } catch {
      // Keep default error message.
    }

    if (res.status === 401) {
      message = "Authentication failed. Please log in again.";
    }

    if (res.status === 403) {
      message = "You do not have permission to perform this action.";
    }

    throw new Error(message);
  }

  if (res.status === 204) {
    return undefined;
  }

  return res.json();
}

async function apiRequest(path, options = {}) {
  const token = localStorage.getItem("adminToken");

  const headers = new Headers(options.headers || {});

  if (options.body && !headers.has("Content-Type")) {
    headers.set("Content-Type", "application/json");
  }

  headers.set("Accept", "application/json");

  if (token) {
    headers.set("Authorization", `Bearer ${token}`);
  }

  const res = await fetch(`${API_BASE_URL}${path}`, {
    ...options,
    headers,
  });

  return handleResponse(res);
}

// CONTACT
export async function submitContactForm(payload) {
  return apiRequest("/contact", {
    method: "POST",
    body: JSON.stringify(payload),
  });
}

// PUBLIC BLOG
export async function getBlogPosts() {
  return apiRequest("/blog");
}

export async function getBlogPostSlug(slug) {
  return apiRequest(`/blog/${encodeURIComponent(slug)}`);
}

// ADMIN BLOG
export async function getAdminBlogPosts() {
  return apiRequest("/blog/admin");
}

export async function createBlogPost(payload) {
  return apiRequest("/blog", {
    method: "POST",
    body: JSON.stringify(payload),
  });
}

export async function updateBlogPost(id, payload) {
  return apiRequest(`/blog/${encodeURIComponent(id)}`, {
    method: "PUT",
    body: JSON.stringify(payload),
  });
}

export async function publishBlogPost(id) {
  return apiRequest(
    `/blog/${encodeURIComponent(id)}/publish`,
    { method: "POST" }
  );
}

export async function unpublishBlogPost(id) {
  return apiRequest(
    `/blog/${encodeURIComponent(id)}/unpublish`,
    { method: "POST" }
  );
}

export async function deleteBlogPost(id) {
  return apiRequest(`/blog/${encodeURIComponent(id)}`, {
    method: "DELETE",
  });
}
