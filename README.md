# 🌊 Mailer

**Gmail, 네이버 메일 등 다양한 이메일 SMTP 서버에 연결하여 메일을 발송하는 C# 기반 라이브러리입니다.**

ERP 프로그램의 상용 메일 발송 기능을 위해 **2022년 약 2개월간 단독 개발한 프로젝트**입니다.
2022년 7월 개발 완료 후 실제 서비스에 적용되었습니다.

<br/>

## 📌 1. 프로젝트 개요

| 항목 | 내용 |
|---|---|
| 개발 언어 | C# |
| 제작 기간 | 2022년 5월 ~ 6월 (약 2개월) |
| 개발 인원 | 1명 |
| 개발 목적 | ERP 프로그램의 상용 이메일 발송 기능 구현 |
| 상용 적용 | 2022년 7월 |
| 라이선스 | MIT License |

<br/>

## 📌 2. 사양

### 2.1. 지원 프로토콜

| 구분 | 프로토콜 | 지원 여부 |
|---|---|---|
| 메일 발송 | SMTP | 지원 |
| 메일함 접근 및 관리 | IMAP | 지원 |
| 메일 수신 | POP3 | 미지원 |

### 2.2. 주요 기능

| 기능 | 설명 |
|---|---|
| SMTP 메일 발송 | Gmail, 네이버, Daum 등 다양한 SMTP 서버를 통한 메일 발송 |
| 파일 첨부 | 첨부파일을 포함한 메일 전송 |
| 다중 수신자 | 수신자, 참조 및 숨은참조 설정 |
| IMAP 메일함 관리 | 서버 메일함 접근 및 관리 |
| 보낸메일함 저장 | 발송 메시지를 서버의 보낸메일함에 저장 |
| 사용자 지정 SMTP | 서버 주소, 포트 및 인증 정보 직접 설정 |

### 2.3. SMTP 서버 설정

| 메일 서비스 | SMTP 서버 | 포트 | 보안 연결 |
|---|---|---|---|
| Gmail | smtp.gmail.com | 587 | TLS |
| 네이버 | smtp.naver.com | 587 / 465 | TLS / SSL |
| Daum | smtp.daum.net | 465 | SSL/TLS |

**공식 설정 문서**

- [Gmail SMTP 설정](https://support.google.com/mail/answer/7104828?hl=ko)
- [네이버 IMAP/SMTP 설정](https://help.naver.com/service/30029/contents/21344?lang=ko)
- [Daum SMTP 서버 설정](https://cs.daum.net/faq/service/43/category/9234/detail/17988)

<br/>

## 📌 3. 프로젝트 구성 및 구동 방식

### 3.1. 프로젝트 구조

```mermaid
flowchart TD
    W["Mailer.Wpf<br/>데스크톱 UI"]
    A["Mailer.WebApi<br/>외부 서비스 연동"]

    subgraph C["Mailer.Core"]
        M["MailService"]
        S["SMTP 발송 처리"]
        I["Imap / ImapBase"]

        M --> S
        M --> I
    end

    W --> M
    A --> M

    S --> SS["SMTP 서버"]
    I --> IS["IMAP 서버"]
```

메일 발송 로직을 독립적인 Mailer.Core 라이브러리로 구성했습니다.

WPF 응용프로그램과 Web API에서 동일한 MailService를 사용하여 메일 발송 로직의 재사용성을 확보했습니다.

### 3.2. 메일 발송 구동 방식

```mermaid
sequenceDiagram
    participant A as WPF / Web API
    participant M as MailService
    participant S as SMTP Server
    participant I as IMAP Server

    A->>M: SendMail()
    Note over M: 발송 정보 및 메시지 구성

    M->>S: SMTP 메일 전송
    S-->>M: 전송 결과

    opt 지원 방식 및 보낸메일함 저장 설정 충족
        M->>I: IMAP 로그인
        M->>I: MessageAppend("Sent")
        I-->>M: 저장 결과
    end

    M-->>A: XmlDocument 결과 반환
```

SMTP를 통해 메일을 발송하고, 보낸메일함 저장 조건에 따라 IMAP을 이용해 발송 메시지를 서버에 저장합니다.

메일 발송 결과는 XmlDocument 형식으로 반환합니다.

<br/>

## 📌 4. 사용 전 계정 설정

외부 SMTP 프로그램으로 메일을 발송하려면 메일 서비스에서 요구하는 2단계 인증 및 앱 비밀번호 설정이 필요할 수 있습니다.

### 4.1. Gmail

1. Google 계정에서 2단계 인증을 설정합니다.
2. 앱 비밀번호를 생성합니다.
3. SMTP 서버 및 인증 정보를 설정합니다.

- [Google 계정](https://myaccount.google.com/)
- [Google 앱 비밀번호](https://support.google.com/accounts/answer/185833?hl=ko)

### 4.2. 네이버

1. 환경설정에서 POP3/IMAP 관련 설정을 확인합니다.
2. 2단계 인증을 설정합니다.
3. 애플리케이션 비밀번호를 생성합니다.
4. SMTP 서버 및 인증 정보를 설정합니다.

- [네이버 애플리케이션 비밀번호](https://help.naver.com/service/5640/contents/8584?lang=ko&osType=COMMONOS)

### 4.3. Daum

1. 설정에서 IMAP/POP3 사용을 활성화합니다.
2. 2단계 인증 및 앱 비밀번호를 설정합니다.
3. SMTP 서버 및 인증 정보를 설정합니다.

<br/>

## 📌 5. POP3 미지원 배경

Mailer는 메일 발송에 SMTP를 사용하고, 서버 메일함 접근 및 관리에 IMAP을 사용합니다.

### 5.1. POP3와 IMAP 비교

| 비교 항목 | POP3 | IMAP |
|---|---|---|
| 기본 목적 | 서버에서 메일 가져오기 | 서버 메일함 접근 및 관리 |
| 서버 폴더 관리 | 미지원 | 지원 |
| 보낸메일함 메시지 저장 | 미지원 | APPEND 명령을 통해 지원 |

### 5.2. IMAP을 선택한 이유

2022년 개발 과정에서 **SMTP 발송 후 보낸메일함에 발송 메시지가 저장되지 않는 문제**를 발견했습니다.

POP3는 서버에서 메일을 가져오는 데 초점을 두지만, IMAP은 서버의 메일함에 직접 접근하여 메시지를 추가하고 관리할 수 있습니다.

따라서 SMTP로 발송한 메시지를 서버의 보낸메일함에 저장하기 위해 IMAP을 선택했으며, POP3는 지원 대상에서 제외했습니다.

**참고 표준**

- [RFC 9051 — IMAP4rev2](https://www.rfc-editor.org/rfc/rfc9051)
- [RFC 6409 — 메일 제출](https://www.rfc-editor.org/rfc/rfc6409)

<br/>

## 🗓️ 6. 개발 및 운영 이력

| 시기 | 개발 및 운영 이력 |
|---|---|
| 2022년 5월 ~ 6월 | 상용 ERP 메일 발송 기능 설계 및 단독 개발 |
| 2022년 7월 | 개발 완료 및 상용 프로그램 적용 |
| 2022년 7월 이후 | 상용 프로그램 운영 및 유지보수 |
| 2026년 11월 | WPF 기반 메일 발송 프로그램 구성 |
| 2026년 12월 | ASP.NET Web API 기반 외부 호출 기능 구현 및 Azure App Service 배포 |

<br/>

## 📜 7. 라이선스

이 프로젝트는 **MIT License**를 적용합니다.

자세한 조건은 [LICENSE](./LICENSE) 파일을 확인하세요.
