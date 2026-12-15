import axios from 'axios'
import FormData from 'form-data'
import { useNavigate } from "react-router-dom"
import { useState } from 'react'

function NewBook() {
    const BASE_URL = 'https://localhost:63018/api/books';
    const navigate = useNavigate();

    const [cover, setCover] = useState(null);

    const handleCoverUpload = () => {
        const cover_form = document.getElementById('book-cover-input');
        console.log(cover_form.files);
        if (cover_form.files) {
            setCover(cover_form.files[0]);
            console.log(cover_form.files[0]);
        }
        else {
            setCover(null);
        }
    }

    const handleBookSubmit = async () => {
        event.preventDefault();
        var book_title = document.getElementById('book-title-input').value;
        var book_author = document.getElementById('book-author-input').value;
        var book_desc = document.getElementById('book-desc-input').value;

        if (book_title.length > 0 && book_author.length > 0 && book_desc.length > 0) {
            const book_data = new FormData()
            book_data.append("title", book_title);
            book_data.append("description", book_desc);
            book_data.append("author", book_author);
            book_data.append("coverImageFile", cover);

            try {
                await axios.post(BASE_URL, book_data, {
                    headers: {
                        'Content-Type': 'multipart/form-data'
                    }
                });
                navigate("/");
            }
            catch (err) {
                console.log(err);
            }
            finally {
                console.log("Done");
            }
        }
    };

    return (
        <div className="new-book">
            <form className="new-book-form" onSubmit={handleBookSubmit} encType="multipart/form-data">
                <div className="book-title">
                    <label className="submit-label">Book Title* </label>
                    <input className="book-title-input" id="book-title-input" type="text" />
                </div>
                <div className="book-author">
                    <label className="submit-label">Book Author* </label>
                    <input className="book-author-input" id="book-author-input" type="text" />
                </div>
                <div className="book-desc">
                    <label className="submit-label">Book Description* </label>
                    <input className="book-desc-input" id="book-desc-input" type="text" />
                </div>
                <div className="book-cover">
                    <label className="submit-label">Book Cover </label>
                    <input className="book-cover-input" id="book-cover-input" type="file" onChange={handleCoverUpload} />
                </div>

                <button type="submit" className="new-book-btn">Submit New Book</button>
            </form>
        </div>
    );
}

export default NewBook;