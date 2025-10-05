document.addEventListener("DOMContentLoaded", async () => {
  const booksContainer = document.getElementById("books-container");
  booksContainer.innerHTML = "<p>Loading books...</p>";

  try {
    const response = await fetch("/api/book");
    if (!response.ok) {
      booksContainer.innerHTML = "<p>⚠️ Failed to load books.</p>";
      return;
    }

    const books = await response.json();

    if (books.length === 0) {
      booksContainer.innerHTML = "<p>No books found.</p>";
      return;
    }

    // Render all books automatically
    booksContainer.innerHTML = books
      .map(
        (b) => `
        <div class="book-card">
          <h3>${b.title}</h3>
          <p><strong>Author:</strong> ${b.author?.name ?? "Unknown"}</p>
          <p><strong>Category:</strong> ${b.category?.name ?? "Uncategorized"}</p>
        </div>`
      )
      .join("");
  } catch (error) {
    console.error(error);
    booksContainer.innerHTML = "<p>❌ Error loading books.</p>";
  }
});
