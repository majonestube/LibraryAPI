$(document).ready(function() {
  const booksContainer = document.getElementById("books-container");
  booksContainer.innerHTML = "<p>Loading books...</p>";
  var baseUrl = "http://localhost:5191/api/book"

  fetchAllBooks();

  function fetchAllBooks() {
    $.ajax({
      url: `${baseUrl}`,
      type: 'GET',
      success: function(response) {
        displayData(response)
      },
      error: function(xhr, status, error) {
        $('#message').text('Error (fetched data): ' + error);
      }
    })
  }

  function displayData(data) {
    booksContainer.innerHTML = '';

    if (Array.isArray(data) && data.length > 0) {
      var html = ``;
      data.forEach(function(b) {
        html += `
          <div class="book-card">
            <h3>${b.title}</h3>
            <p><strong>Author:</strong> ${b.author?.firstName ?? "Unknown"} ${b.author?.lastName}</p>
            <p><strong>Category:</strong> ${b.category?.categoryName ?? "Uncategorized"}</p>
          </div>`
      });

      booksContainer.innerHTML = html;
    }
    else 
      {
        booksContainer.innerHTML = '<p>No books available.</p>';
      }
    }
});



/*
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
          <p><strong>Author:</strong> ${b.author?.firstName ?? "Unknown"} ${b.author?.lastName}</p>
          <p><strong>Category:</strong> ${b.category?.categoryName ?? "Uncategorized"}</p>
        </div>`
      )
      .join("");
  } catch (error) {
    console.error(error);
    booksContainer.innerHTML = "<p>❌ Error loading books.</p>";
  }
});
*/