import { useEffect, useRef, useState } from "react";
import api from "../../api/api";
import { createStory } from "../../api/storyApi";

interface Props {
    onCreated: () => void;
}

export default function CreateStory({ onCreated }: Props) {

    const fileInputRef = useRef<HTMLInputElement>(null);
    const videoRef = useRef<HTMLVideoElement>(null);
    const canvasRef = useRef<HTMLCanvasElement>(null);

    const [open, setOpen] = useState(false);
    const [stream, setStream] = useState<MediaStream | null>(null);

    const [file, setFile] = useState<File | null>(null);
    const [preview, setPreview] = useState("");

    const [caption, setCaption] = useState("");
    const [loading, setLoading] = useState(false);

    useEffect(() => {

        if (open) {

            startCamera();

        }

        return () => {

            stopCamera();

        };

    }, [open]);

    async function startCamera() {

        try {

            const media = await navigator.mediaDevices.getUserMedia({
                video: true
            });

            setStream(media);

            if (videoRef.current) {

                videoRef.current.srcObject = media;

            }

        }
        catch {

            console.log("Camera not available");

        }

    }

    function stopCamera() {

        stream?.getTracks().forEach(x => x.stop());

    }

    function capturePhoto() {

        if (!videoRef.current || !canvasRef.current)
            return;

        const video = videoRef.current;
        const canvas = canvasRef.current;

        canvas.width = video.videoWidth;
        canvas.height = video.videoHeight;

        const ctx = canvas.getContext("2d");

        ctx?.drawImage(video, 0, 0);

        canvas.toBlob(blob => {

            if (!blob)
                return;

            const image = new File(
                [blob],
                "story.jpg",
                {
                    type: "image/jpeg"
                });

            setFile(image);

            setPreview(URL.createObjectURL(image));

            stopCamera();

        }, "image/jpeg");

    }

    function chooseFile() {

        fileInputRef.current?.click();

    }

    function handleFile(e: React.ChangeEvent<HTMLInputElement>) {

        if (!e.target.files?.length)
            return;

        const image = e.target.files[0];

        setFile(image);

        setPreview(URL.createObjectURL(image));

        stopCamera();

    }

    async function uploadStory() {

        if (!file)
            return;

        try {

            setLoading(true);

            const formData = new FormData();

            formData.append("file", file);

            const upload = await api.post(
                "/Upload/image",
                formData,
                {
                    headers: {
                        "Content-Type": "multipart/form-data"
                    }
                });

            await createStory(
                upload.data.imageUrl,
                caption
            );

            alert("Story uploaded successfully");

            setCaption("");
            setPreview("");
            setFile(null);
            setOpen(false);

            onCreated();

        }
        catch (err) {

            console.log(err);

            alert("Upload failed");

        }
        finally {

            setLoading(false);

        }

    }

    return (

        <>
            <button
    onClick={() => setOpen(true)}
    className="flex flex-col items-center shrink-0"
>
    <div className="relative">

        <img
            src="https://ui-avatars.com/api/?name=You"
            className="w-20 h-20 rounded-full border-4 border-white object-cover shadow"
        />

        <div
            className="absolute bottom-1 right-1
            w-7 h-7 rounded-full
            bg-blue-600 border-2 border-white
            flex items-center justify-center
            text-white text-lg font-bold"
        >
            +
        </div>

    </div>

    <span className="text-xs mt-2 font-medium">
        Your Story
    </span>

</button>

            {open && (

                <div className="fixed inset-0 bg-black/70 flex items-center justify-center z-50">

                    <div className="bg-white rounded-xl w-[420px] p-5">

                        <h2 className="text-xl font-bold mb-4">
                            Create Story
                        </h2>

                        {!preview ? (

                            <>
                                <video
                                    ref={videoRef}
                                    autoPlay
                                    playsInline
                                    className="rounded-lg w-full h-72 bg-black object-cover"
                                />

                                <div className="flex gap-3 mt-4">

                                    <button
                                        onClick={capturePhoto}
                                        className="flex-1 bg-blue-600 text-white py-2 rounded-lg"
                                    >
                                        📷 Capture
                                    </button>

                                    <button
                                        onClick={chooseFile}
                                        className="flex-1 bg-gray-200 py-2 rounded-lg"
                                    >
                                        ⬆ Upload
                                    </button>

                                </div>
                            </>

                        ) : (

                            <>
                                <img
                                    src={preview}
                                    className="rounded-lg w-full h-72 object-cover"
                                />

                                <input
                                    className="border rounded-lg w-full mt-4 p-3"
                                    placeholder="Caption"
                                    value={caption}
                                    onChange={(e) => setCaption(e.target.value)}
                                />

                                <div className="flex gap-3 mt-4">

                                    <button
                                        onClick={uploadStory}
                                        disabled={loading}
                                        className="flex-1 bg-blue-600 text-white py-2 rounded-lg"
                                    >
                                        {loading ? "Uploading..." : "Share Story"}
                                    </button>

                                    <button
                                        onClick={() => {

                                            setPreview("");
                                            setFile(null);

                                            startCamera();

                                        }}
                                        className="flex-1 bg-gray-200 py-2 rounded-lg"
                                    >
                                        Retake
                                    </button>

                                </div>
                            </>

                        )}

                        <button
                            onClick={() => {

                                stopCamera();
                                setOpen(false);

                            }}
                            className="w-full mt-4 text-red-600"
                        >
                            Close
                        </button>

                        <canvas
                            ref={canvasRef}
                            hidden
                        />

                        <input
                            ref={fileInputRef}
                            hidden
                            type="file"
                            accept="image/*"
                            onChange={handleFile}
                        />

                    </div>

                </div>

            )}

        </>

    );

}