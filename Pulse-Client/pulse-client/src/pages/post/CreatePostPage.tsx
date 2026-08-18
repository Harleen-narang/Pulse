import { useState } from "react";
import MainLayout from "../../layouts/MainLayout";
import api from "../../api/api";

export default function CreatePostPage() {

    const [caption, setCaption] = useState("");
    const [file, setFile] = useState<File | null>(null);
    const [loading, setLoading] = useState(false);
    const [location, setLocation] = useState("");

    async function handlePost() {

        try {

            setLoading(true);

            if (!file) {
                alert("Please select an image");
                return;
            }

            // Upload Image
            const formData = new FormData();
            formData.append("file", file);

            const uploadResponse = await api.post(
                "/Upload/image",
                formData,
                {
                    headers: {
                        "Content-Type": "multipart/form-data"
                    }
                });

            console.log(uploadResponse.data);

            const imageUrl = uploadResponse.data.imageUrl;
            console.log({
    caption,
    imageUrl,
    location
});

            // Create Post
            const postResponse = await api.post("/Posts", {
                caption: caption,
                imageUrl: imageUrl,
                location: location
            });

            console.log(postResponse.data);

            alert("Post Created Successfully");

        }
        catch (err) {

            console.log(err);

            alert("Something went wrong");

        }
        finally {

            setLoading(false);

        }

    }

    return (

        <MainLayout>

            <div className="bg-white rounded-xl shadow p-6 max-w-2xl">

                <h1 className="text-3xl font-bold mb-6">
                    Create Post
                </h1>

                <textarea
                    value={caption}
                    onChange={(e) => setCaption(e.target.value)}
                    placeholder="What's on your mind?"
                    className="border rounded-lg w-full h-40 p-3"
                />
<input
    type="text"
    placeholder="Add location (optional)"
    value={location}
    onChange={(e) => setLocation(e.target.value)}
    className="border rounded-lg w-full mt-4 p-3"
/>
                <input
                    type="file"
                    className="mt-4"
                    onChange={(e) => {

                        if (e.target.files)
                            setFile(e.target.files[0]);

                    }}
                />

                <button
                    onClick={handlePost}
                    disabled={loading}
                    className="bg-blue-600 text-white px-6 py-2 rounded-lg mt-5"
                >
                    {loading ? "Posting..." : "Post"}
                </button>

            </div>

        </MainLayout>
    );
}