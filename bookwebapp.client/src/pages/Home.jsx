import '../css/Home.css'
import BookCard from '../components/BookCard'
import { useState, useEffect } from 'react'
import { Link } from 'react-router'
import axios from 'axios'

function Home() {
    const BASE_URL = 'https://localhost:63018/api/books';
    const [searchQuery, setSearchQuery] = useState("");
    const [books, setBooks] = useState([]);
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        const loadAllBooks = async () => {
            try {
                const bookData = (await axios.get(BASE_URL)).data;
                setBooks(bookData)
                console.log(bookData)
            } catch (err) {
                console.log(err);
            } finally {
                setLoading(false);
            }
        };
        loadAllBooks();
    }, [])

    const handleSearch = () => { };

    return (
        <div className="home">
            <form onSubmit={handleSearch} className="search-form">
                <input
                    type="text"
                    placeholder="Search for books..."
                    className="search-bar"
                    value={searchQuery}
                    onChange={(e) => setSearchQuery(e.target.value)}
                />
                <button type="submit" className="search-button">Search</button>
            </form>
            <div className="books-grid">
                {books.map((book) => (<BookCard book={book} key={book.id} />))}
            </div>
            {loading ? (
                <div className="loading">Loading...</div>
            ) : (
                <div className="new-book-form">
                    <Link to="/NewBook">
                        <button type="button" className="new-book-button">New Book</button>
                    </Link>
                </div>
            )}
        </div>
    );
}

export default Home;