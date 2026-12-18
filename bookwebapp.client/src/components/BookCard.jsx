import "../css/BookCard.css"

function BookCard({ book }) {
    var image_path = '../images/books/' + book.coverImageUrl
    function onMoreClicked() {
        alert("clicked");
    }
    return <div className = "book-card">
        <div className="book-cover">
            <img src={image_path} alt={book.title} />
            <div className="book-overlay">
                <button className="btn-more" onClick={onMoreClicked} >
                    View
                </button>
            </div>
        </div>
        <div className="book-info">
            <h3>{book.title}</h3>
            <p>{book.author}</p>
        </div>
    </div>
}

export default BookCard;