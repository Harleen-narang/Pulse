import { useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { useForm } from "react-hook-form";
import { FaEye, FaEyeSlash } from "react-icons/fa";
import { login } from "../../services/authService";
import { useAuth } from "../../context/AuthContext";

interface LoginForm {
    email: string;
    password: string;
}

export default function LoginPage() {

    const { register, handleSubmit } = useForm<LoginForm>();

    const auth = useAuth();

    const navigate = useNavigate();

    const [showPassword, setShowPassword] = useState(false);

    const [loading, setLoading] = useState(false);

    const [error, setError] = useState("");

    async function onSubmit(data: LoginForm) {

        try {

            setLoading(true);

            setError("");

            const result = await login(data);

            auth.login(result.data.token, {
                userId: result.data.userId,
                firstName: result.data.firstName,
                lastName: result.data.lastName,
                username: result.data.username,
                email: result.data.email,
                profileImageUrl: result.data.profileImageUrl,
            });

            navigate("/home");

        }
        catch {

            setError("Invalid email or password.");

        }
        finally {

            setLoading(false);

        }

    }

    return (

        <div className="min-h-screen bg-gradient-to-br from-rose-500 via-fuchsia-600 to-violet-700 flex justify-center items-center px-5">

            <div className="bg-white rounded-3xl shadow-2xl w-full max-w-md p-8">

                <div className="text-center">

                    <h1 className="text-5xl font-bold text-pink-600">
                        Pulse
                    </h1>

                    <p className="text-gray-500 mt-3">
                        Share your moments with the world.
                    </p>

                </div>

                <form
                    onSubmit={handleSubmit(onSubmit)}
                    className="mt-8 space-y-5"
                >

                    {error && (

                        <div className="bg-red-100 text-red-600 rounded-xl p-3 text-sm">

                            {error}

                        </div>

                    )}

                    <div>

                        <label className="font-medium">
                            Email
                        </label>

                        <input
                            {...register("email")}
                            type="email"
                            placeholder="Enter email"
                            className="w-full mt-2 border rounded-xl p-3 outline-none focus:ring-2 focus:ring-blue-500"
                        />

                    </div>

                    <div>

                        <label className="font-medium">
                            Password
                        </label>

                        <div className="relative mt-2">

                            <input
                                {...register("password")}
                                type={showPassword ? "text" : "password"}
                                placeholder="Enter password"
                                className="w-full border rounded-xl p-3 pr-12 outline-none focus:ring-2 focus:ring-blue-500"
                            />

                            <button
                                type="button"
                                onClick={() => setShowPassword(!showPassword)}
                                className="absolute right-4 top-4 text-gray-500"
                            >

                                {showPassword
                                    ? <FaEyeSlash />
                                    : <FaEye />}

                            </button>

                        </div>

                    </div>

                    <div className="flex justify-between items-center text-sm">

                        <label className="flex items-center gap-2">

                            <input type="checkbox" />

                            Remember me

                        </label>

                        <button
                            type="button"
                            className="text-blue-600 hover:underline"
                        >
                            Forgot Password?
                        </button>

                    </div>

                    <button
                        disabled={loading}
                        className="w-full bg-pink-600 hover:bg-fuchsia-700 transition text-white rounded-xl py-3 font-semibold"
                    >

                        {loading
                            ? "Logging in..."
                            : "Login"}

                    </button>

                </form>

                <div className="mt-8 text-center text-gray-500">

                    Don't have an account?

                    <Link
                        to="/register"
                        className="text-blue-600 font-semibold ml-2 hover:underline"
                    >
                        Create Account
                    </Link>

                </div>

            </div>

        </div>

    );

}