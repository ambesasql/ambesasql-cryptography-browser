const ALGORITHM = 'AES-GCM';
const TAG_LENGTH_BITS = 128;

function importKey(key) {
    return crypto.subtle.importKey('raw', key, ALGORITHM, false, ['encrypt', 'decrypt']);
}

function parameters(nonce, associatedData) {
    return { name: ALGORITHM, iv: nonce, additionalData: associatedData, tagLength: TAG_LENGTH_BITS };
}

export function copyIn(view) {
    return view.slice();
}

export function copyOut(source, start, destination) {
    destination.set(source.subarray(start, start + destination.length));
}

export async function encrypt(key, nonce, plainText, associatedData) {
    const cryptoKey = await importKey(key);
    return new Uint8Array(await crypto.subtle.encrypt(parameters(nonce, associatedData), cryptoKey, plainText));
}

export async function decrypt(key, nonce, cipherText, tag, associatedData) {
    const cryptoKey = await importKey(key);
    const cipherTextAndTag = new Uint8Array(cipherText.length + tag.length);
    cipherTextAndTag.set(cipherText);
    cipherTextAndTag.set(tag, cipherText.length);
    try {
        return new Uint8Array(await crypto.subtle.decrypt(parameters(nonce, associatedData), cryptoKey, cipherTextAndTag));
    } catch (error) {
        if (error.name === 'OperationError') return null;
        throw error;
    }
}
