--
-- PostgreSQL database dump
--

\restrict YNOdHuNpmsEE06ldAKdWuSoXX8HWhaGaKhOylBvQTY6cFcpSVQZYUXMecPJTSjf

-- Dumped from database version 18.6
-- Dumped by pg_dump version 18.6

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET transaction_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

--
-- Data for Name: supplier; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.supplier VALUES (1, 'EuroTextile GmbH', 'Оптовик', '+491512345678', 'contact@eurotextile.de');
INSERT INTO public.supplier VALUES (2, 'Vintage Express', 'Сток-центр', '+48225550199', 'info@vintageexpress.pl');
INSERT INTO public.supplier VALUES (3, 'Global Recycle Ltd', 'Переробник', '+442079460921', 'sales@globalrecycle.co.uk');
INSERT INTO public.supplier VALUES (7, 'Gog Recycle', 'Переробник', '+232323131', 'greczcle@gmail.com');
INSERT INTO public.supplier VALUES (14, 'Test', 'Оптовик', '+1233213123', 'test@email');
INSERT INTO public.supplier VALUES (15, 'Test', 'Оптовик', '+1233213123', 'test@email');
INSERT INTO public.supplier VALUES (16, '2', 'Переробник', '2', '2');
INSERT INTO public.supplier VALUES (22, 'testttttt', 'Переробник', 'dasdas', 'sdasdasd');


--
-- Data for Name: batch; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.batch VALUES (1, 1001, '2026-01-15', 15000, 250, 1);
INSERT INTO public.batch VALUES (2, 1002, '2026-02-01', 8500, 120, 2);
INSERT INTO public.batch VALUES (4, 1004, '2026-03-01', 20000, 300, 3);
INSERT INTO public.batch VALUES (5, 1005, '2026-03-05', 9500, 150, 2);
INSERT INTO public.batch VALUES (3, 1003, '2026-02-10', 12000, 1, 1);
INSERT INTO public.batch VALUES (13, 131, '2026-11-20', 131, 1313, 2);
INSERT INTO public.batch VALUES (14, 1, '2026-11-25', 11, 111, 14);


--
-- Data for Name: item; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.item VALUES (2, 'Гарне', 'L', 800, 500, '2026-01-20', 'В ассортименті', 1);
INSERT INTO public.item VALUES (3, 'Чудове', 'S', 1500, 1500, '2026-02-03', 'Продано', 2);
INSERT INTO public.item VALUES (4, 'є нюанс', 'XL', 400, 250, '2026-02-12', 'В ассортименті', 3);
INSERT INTO public.item VALUES (5, 'Як нове', 'M', 950, 700, '2026-03-02', 'В ассортименті', 4);
INSERT INTO public.item VALUES (6, 'Чудове', 'XS', 1100, 1100, '2026-03-06', 'Продано', 5);
INSERT INTO public.item VALUES (1, 'Ідеальне (з біркой)', 'M', 1200, 1200, '2026-01-20', 'В ассортименті', 1);
INSERT INTO public.item VALUES (9, 'Ідеальне (з біркой)', 'XL', 55, 7, '2026-11-22', 'В ассортименті', 4);


--
-- Name: batch_batch_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.batch_batch_id_seq', 14, true);


--
-- Name: item_item_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.item_item_id_seq', 9, true);


--
-- Name: supplier_supplier_id_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.supplier_supplier_id_seq', 25, true);


--
-- PostgreSQL database dump complete
--

\unrestrict YNOdHuNpmsEE06ldAKdWuSoXX8HWhaGaKhOylBvQTY6cFcpSVQZYUXMecPJTSjf

