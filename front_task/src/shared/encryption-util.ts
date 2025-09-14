import { JSEncrypt } from 'jsencrypt';

const publicKey = `-----BEGIN PUBLIC KEY-----
  MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAskgPKBcNpz71mi4NSYa5
  mazJrO0WZim7T2yy7qPxk2NqQE7OmWWakLJcaeUYnI0kO3yC57vck66RPCjKxWuW
  SGZ7dHXe0bWb5IXjcT4mNdnUIalR+lV8czsoH/wDUvkQdG1SJ+IxzW64WvoaCRZ+
  /4wBF2cSUh9oLwGEXiodUJ9oJXFZVPKGCEjPcBI0vC2ADBRmVQ1sKsZg8zbHN+gu
  U9rPLFzN4YNrCnEsSezVw/W1FKVS8J/Xx4HSSg7AyVwniz8eHi0e3a8VzFg+H09I
  5wK+w39sjDYfAdnJUkr6PjtSbN4/Sg/NMkKB2Ngn8oj7LCfe/7RNqIdiS+dQuSFg
  eQIDAQAB
  -----END PUBLIC KEY-----`;
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'  // أو حطها فـ appConfig لو عايز
})
export class EncryptionUtil {
 encryptWithPublicKey(data: string): string {
    // const encryptor = new JSEncrypt();
    // encryptor.setPublicKey(publicKey);

const encryptor = new JSEncrypt();
encryptor.setPublicKey(publicKey);

const encrypted = encryptor.encrypt(data);

console.log('Encrypted:', encrypted); // لازم يطبع قيمة مش null
    if (!encrypted) {
      return '-1';
    }

    return encrypted; 
  }
}
