import '../css/Home.css'
import BookCard from '../components/BookCard'
import { useState, useEffect } from 'react'
import { Link } from 'react-router'
import axios from 'axios'

function Home() {
    const BASE_URL = 'https://localhost:63018/api/books';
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

    return (
        <div className="home">
            <div className="home-header">
                <img src="../images/site-bg/home-bg.jpg" className="top-bg"></img>
                <h1 className="top-title">Book App</h1>
                <p className="header-text">Book App is an site for all who love to read. Made to showcase web-development abilities of Jinn.</p>
            </div>
            <div className="books-grid">
                {books.map((book) => (<BookCard book={book} key={book.id} />))}
            </div>
            {loading ? (
                <div className="loading">Loading...</div>
            ) : (
                <div className="new-book-form">
                    <Link to="/new_book">
                        <button type="button" className="new-book-button">New Book</button>
                    </Link>
                </div>
            )}
        </div>
    );
}

export default Home;