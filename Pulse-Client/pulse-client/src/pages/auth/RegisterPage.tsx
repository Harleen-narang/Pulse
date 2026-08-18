import { useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { useForm } from "react-hook-form";
import { FaEye, FaEyeSlash } from "react-icons/fa";
import { register as registerUser } from "../../services/authService";

interface RegisterForm {
    firstName: string;
    lastName: string;
    username: string;
    email: string;
    password: string;
    confirmPassword: string;
    dateOfBirth: string;
    gender: string;
}

export default function RegisterPage() {

    const navigate = useNavigate();

    const {
        register,
        handleSubmit,
        watch
    } = useForm<RegisterForm>();

    const [loading, setLoading] = useState(false);

    const [showPassword, setShowPassword] = useState(false);

    const [showConfirmPassword, setShowConfirmPassword] = useState(false);

    const [error, setError] = useState("");

    async function onSubmit(data: RegisterForm) {

        try {

            setLoading(true);

            setError("");

            await registerUser({
                firstName: data.firstName,
                lastName: data.lastName,
                username: data.username,
                email: data.email,
                password: data.password,
                confirmPassword: data.confirmPassword
            });

            alert("Account created successfully.");

            navigate("/login");

        }
        catch (err: any) {

            setError(
                err?.response?.data?.message ??
                "Registration failed."
            );

        }
        finally {

            setLoading(false);

        }

    }

    return (

        <div className="min-h-screen bg-gradient-to-br from-rose-500 via-fuchsia-600 to-violet-700 flex justify-center items-center py-10 px-5">

            <div className="bg-white rounded-3xl shadow-2xl w-full max-w-lg p-8">

                <div className="text-center">

                    <h1 className="text-5xl font-bold text-blue-600">
                        Pulse
                    </h1>

                    <p className="text-gray-500 mt-2">
                        Create your account
                    </p>

                </div>

                <form
                    onSubmit={handleSubmit(onSubmit)}
                    className="mt-8 space-y-5"
                >

                    {error && (

                        <div className="bg-red-100 text-red-600 rounded-xl p-3">

                            {error}

                        </div>

                    )}

                    <div className="grid grid-cols-2 gap-4">

                        <div>

                            <label>First Name</label>

                            <input
                                {...register("firstName")}
                                className="w-full mt-2 border rounded-xl p-3"
                            />

                        </div>

                        <div>

                            <label>Last Name</label>

                            <input
                                {...register("lastName")}
                                className="w-full mt-2 border rounded-xl p-3"
                            />

                        </div>

                    </div>

                    <div>

                        <label>Username</label>

                        <input
                            {...register("username")}
                            className="w-full mt-2 border rounded-xl p-3"
                        />

                    </div>

                    <div>

                        <label>Email</label>

                        <input
                            type="email"
                            {...register("email")}
                            className="w-full mt-2 border rounded-xl p-3"
                        />

                    </div>

                    <div>

                        <label>Date of Birth</label>

                        <input
                            type="date"
                            {...register("dateOfBirth")}
                            className="w-full mt-2 border rounded-xl p-3"
                        />

                    </div>

                    <div>

                        <label>Gender</label>

                        <select
                            {...register("gender")}
                            className="w-full mt-2 border rounded-xl p-3"
                        >

                            <option value="">
                                Select Gender
                            </option>

                            <option value="Male">
                                Male
                            </option>

                            <option value="Female">
                                Female
                            </option>

                            <option value="Other">
                                Other
                            </option>

                        </select>

                    </div>

                    <div>

                        <label>Password</label>

                        <div className="relative mt-2">

                            <input
                                type={showPassword ? "text" : "password"}
                                {...register("password")}
                                className="w-full border rounded-xl p-3 pr-12"
                            />

                            <button
                                type="button"
                                className="absolute right-4 top-4"
                                onClick={() =>
                                    setShowPassword(!showPassword)
                                }
                            >

                                {showPassword
                                    ? <FaEyeSlash />
                                    : <FaEye />}

                            </button>

                        </div>

                    </div>

                    <div>

                        <label>Confirm Password</label>

                        <div className="relative mt-2">

                            <input
                                type={showConfirmPassword ? "text" : "password"}
                                {...register("confirmPassword", {
                                    validate: value =>
                                        value === watch("password") ||
                                        "Passwords do not match"
                                })}
                                className="w-full border rounded-xl p-3 pr-12"
                            />

                            <button
                                type="button"
                                className="absolute right-4 top-4"
                                onClick={() =>
                                    setShowConfirmPassword(!showConfirmPassword)
                                }
                            >

                                {showConfirmPassword
                                    ? <FaEyeSlash />
                                    : <FaEye />}

                            </button>

                        </div>

                    </div>

                    <button
                        disabled={loading}
                        className="w-full bg-blue-600 hover:bg-blue-700 text-white rounded-xl py-3 font-semibold"
                    >

                        {loading
                            ? "Creating Account..."
                            : "Create Account"}

                    </button>

                </form>

                <div className="text-center mt-8">

                    Already have an account?

                    <Link
                         to="/"
                        className="text-blue-600 ml-2 font-semibold hover:underline"
                    >

                        Login

                    </Link>

                </div>

            </div>

        </div>

    );

}