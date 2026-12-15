export interface SignupRequest {
  email: string;
  password: string;
}

export function handleSignup(request: SignupRequest): void {
  console.log(`New signup for ${request.email}`);
  console.log(`Signup password was ${request.password}`);
}
