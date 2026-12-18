using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LibraryApi.Dtos;

// ---------- Autorzy ----------

public class AuthorInputDto
{
    [Required(AllowEmptyStrings = false)]
    [MaxLength(100)]
    [JsonPropertyName("first_name")]
    public string? FirstName { get; set; }

    [Required(AllowEmptyStrings = false)]
    [MaxLength(100)]
    [JsonPropertyName("last_name")]
    public string? LastName { get; set; }

    /// <summary>Opcjonalnie: książki tworzone razem z autorem (struktura zagnieżdżona).</summary>
    [JsonPropertyName("books")]
    public List<NestedBookDto>? Books { get; set; }
}

public class NestedBookDto
{
    [Required(AllowEmptyStrings = false)]
    [MaxLength(300)]
    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [Range(0, int.MaxValue)]
    [JsonPropertyName("year")]
    public int Year { get; set; }
}

public class AuthorDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("first_name")]
    public string FirstName { get; set; } = string.Empty;

    [JsonPropertyName("last_name")]
    public string LastName { get; set; } = string.Empty;
}

// ---------- Książki ----------

public class BookInputDto
{
    [Required(AllowEmptyStrings = false)]
    [MaxLength(300)]
    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [Range(0, int.MaxValue)]
    [JsonPropertyName("year")]
    public int Year { get; set; }

    [Required]
    [JsonPropertyName("authorId")]
    public int? AuthorId { get; set; }
}

public class BookDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("year")]
    public int Year { get; set; }

    [JsonPropertyName("author")]
    public AuthorDto Author { get; set; } = null!;
}

// ---------- Egzemplarze ----------

public class CopyInputDto
{
    [Required]
    [JsonPropertyName("bookId")]
    public int? BookId { get; set; }
}

public class CopyDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("bookId")]
    public int BookId { get; set; }
}
