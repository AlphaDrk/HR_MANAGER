// In development, always fetch from the network and do not enable offline support.
// This is because caching would make development more difficult (changes would not
// be reflected on the first load after each change).
// NOTE: Removed no-op fetch handler to avoid runtime warnings during navigation.
